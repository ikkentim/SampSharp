#include "sampsharp-component.hpp"
#include "crash-handler.hpp"
#include "version.hpp"

#include <bitstream.hpp>

#define CFG_DIRECTORY "sampsharp.directory"
#define CFG_ASSEMBLY "sampsharp.assembly"
#define CFG_ENTRY_POINT_TYPE "sampsharp.entry_point_type"
#define CFG_ENTRY_POINT_METHOD "sampsharp.entry_point_method"
#define CFG_DISABLE_CRASH_HANDLER "sampsharp.disable_crash_handler"

static void __CDECL __setOnCleanup(void** cb)
{
    SampSharpComponent::getInstance()->setOnCleanup((on_cleanup_fn)cb);
}

static void __CDECL __setOnFreeComponent(void** cb)
{
    SampSharpComponent::getInstance()->setOnFreeComponent((on_free_component_fn)cb);
}

static void __CDECL __setOnReadyComponent(void** cb)
{
    SampSharpComponent::getInstance()->setOnReady((on_ready_fn)cb);
}

StringView SampSharpComponent::componentName() const
{
    return "SampSharp";
}

SemanticVersion SampSharpComponent::componentVersion() const
{
    return { VERSION_MAJOR, VERSION_MINOR, VERSION_PATCH, 0 };
}

void SampSharpComponent::onLoad(ICore* c)
{
    core_ = c;

    bool disableCrashHandler = *c->getConfig().getBool(CFG_DISABLE_CRASH_HANDLER);
    if (!disableCrashHandler)
    {
        sampsharp::crash::install(c);
    }

#if VERSION_PRERELEASE > 0
    c->logLn(LogLevel::Warning, "SampSharp - You are running a prerelease version of SampSharp. Expect instability and report any issues you encounter to the developers.");
    c->logLn(LogLevel::Warning, "SampSharp - Version: %d.%d.%d prerelease %d", VERSION_MAJOR, VERSION_MINOR, VERSION_PATCH, VERSION_PRERELEASE);
    c->logLn(LogLevel::Warning, "SampSharp - Report issues here: https://github.com/ikkentim/SampSharp/issues");
#endif
}

void SampSharpComponent::provideConfiguration(ILogger& logger, IEarlyConfig& config, const bool defaults)
{
#define initConfigString(key, value)                                                                                   \
    if (defaults || config.getType(key) == ConfigOptionType_None)                                                      \
    {                                                                                                                  \
        config.setString(key, value);                                                                                  \
    }

    initConfigString(CFG_DIRECTORY, "gamemode");
    initConfigString(CFG_ASSEMBLY, "GameMode");
    initConfigString(CFG_ENTRY_POINT_TYPE, "SampSharp.Entrypoint");
    initConfigString(CFG_ENTRY_POINT_METHOD, "Initialize");

    if (defaults || config.getType(CFG_DISABLE_CRASH_HANDLER) == ConfigOptionType_None)
    {
        config.setBool(CFG_DISABLE_CRASH_HANDLER, false);
    }
}

void SampSharpComponent::onInit(IComponentList* components)
{
    // Calling into an older server through the SDK is undefined behaviour, so don't start the game mode at all. The build
    // number is not compared; it is not meaningful for custom server builds.
    const SemanticVersion server = core_->getVersion();
    const SemanticVersion minimum{OPENMP_MIN_VERSION_MAJOR, OPENMP_MIN_VERSION_MINOR, OPENMP_MIN_VERSION_PATCH};
    if (server.compare(minimum, false) < 0)
    {
        core_->logLn(Error,
                     "SampSharp requires open.mp %d.%d.%d or newer, but this server is running %d.%d.%d. The game mode "
                     "has not been loaded. Update your server: https://sampsharp.net/download.html",
                     minimum.major, minimum.minor, minimum.patch, server.major, server.minor, server.patch);
        return;
    }

    // The game mode reads and writes bit streams owned by the server, which requires both to agree on their layout.
    if (core_->getNetworkBitStreamVersion() != NetworkBitStream::Version)
    {
        core_->logLn(
            Error,
            "SampSharp requires a server with NetworkBitStream version %d, but this server has version %d. The "
            "game mode has not been loaded. Update SampSharp or your server: https://sampsharp.net/download.html",
            NetworkBitStream::Version, core_->getNetworkBitStreamVersion());
        return;
    }

    const IConfig& config = core_->getConfig();

    const auto directory = config.getString(CFG_DIRECTORY);
    const auto assembly = config.getString(CFG_ASSEMBLY);
    const auto entry_point_type = config.getString(CFG_ENTRY_POINT_TYPE);
    const auto entry_point_method = config.getString(CFG_ENTRY_POINT_METHOD);

    std::string entry_point = entry_point_type.to_string() + ", " + assembly.to_string();
    const auto full_entry_point = StringView(entry_point);

    const char* error = nullptr;

    // 1) Load hostfxr: The .NET host framework resolver provides functionality for resolving and loading the correct 
    // .NET runtime version based on the runtime configuration provided for the gamemode assembly. Hostfxr is part of
    // the .NET runtime and is loaded from the installation directory of the runtime.
    // The path to hostfxr is resolved using the thin nethost static library we include in our component.
    if (!managed_host_.initialize(&error))
    {
        core_->logLn(Error,
                     "Failed to initialize the .NET host framework resolver. Has the .NET runtime been installed?");
        core_->logLn(Error, "Error message: %s", error);
        return;
    }

    // 2) Load .NET runtime: Load the .NET runtime using hostfxr using the .runtimeconfig.json of the gamemode assembly.
    if (!managed_host_.loadFor(directory, assembly, &error))
    {
        core_->logLn(Error,
                     "Failed to initialize the .NET runtime for '%s/%s'. "
                     "This may happen when the configured gamemode assembly or directory is incorrect, when the runtime"
                     " configuration file (.runtimeconfig.json) for the gamemode assembly cannot be found or when the "
                     "required .NET runtime version ins not installed. ",
                     directory.to_string().c_str(), assembly.to_string().c_str());
        core_->logLn(Error, "Error message returned by the .NET host framework resolver: %s", error);
        return;
    }

    // 3) Load gamemode: Load the gamemode assembly and locate our SampSharp entrypoint. A function pointer to the
    // managed entry point is retrieved.
    on_init_fn on_init;
    if (!managed_host_.getEntryPoint(full_entry_point, entry_point_method, reinterpret_cast<void**>(&on_init), &error))
    {
        core_->logLn(Error, "The entrypoint '%s.%s, %s' could not be found.", entry_point_type.to_string().c_str(),
                     entry_point_method.to_string().c_str(), assembly.to_string().c_str());
        core_->logLn(Error, "Error message: %s", error);
        return;
    }

    SampSharpInfo info{VERSION_API, componentVersion()};
    SampSharpInitParams init{core_, components, &info, __setOnCleanup, __setOnFreeComponent, __setOnReadyComponent};

    on_init(init);
}

void SampSharpComponent::onReady()
{
    if (on_ready_)
    {
        on_ready_();
    }
}

void SampSharpComponent::free()
{
    if (on_cleanup_)
    {
        on_cleanup_();
    }

    delete this;
}

void SampSharpComponent::onFree(IComponent* component)
{
    if (on_free_component_)
    {
        on_free_component_(component);
    }
}

void SampSharpComponent::reset()
{
}

SampSharpComponent* SampSharpComponent::getInstance()
{
    if (instance_ == nullptr)
    {
        instance_ = new SampSharpComponent();
    }
    return instance_;
}
