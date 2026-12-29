@echo off
setlocal enabledelayedexpansion

:: before any shift, which also moves %0
set "SCRIPTDIR=%~dp0"

set "TARGET=%~1"
if "%TARGET%"=="" goto usage
shift

set "ACTION="
if /i "%~1"=="test" (
    set "ACTION=test"
    shift
) else if /i "%~1"=="publish" (
    set "ACTION=publish"
    shift
)

set "CI_VERSION="
set "NO_BUILD_ARG="
set "COMPONENT_ARCH="

:parse_options
if "%~1"=="" goto options_done

if /i "%~1"=="--no-build" (
    set "NO_BUILD_ARG=--no-build"
    shift
    goto parse_options
)

if /i "%~1"=="--x86" (
    set "COMPONENT_ARCH=x86"
    shift
    goto parse_options
)

set "ARG=%~1"
if /i "!ARG:~0,10!"=="--version=" (
    set "CI_VERSION=!ARG:~10!"
    if "!CI_VERSION!"=="" goto missing_version
    shift
    goto parse_options
)

if /i "%~1"=="--version" (
    if "%~2"=="" goto missing_version
    set "CI_VERSION=%~2"
    shift
    shift
    goto parse_options
)

echo Invalid option: %~1
goto usage

:missing_version
echo Missing value for --version
exit /b 1

:options_done

if /i "%TARGET%"=="legacy-plugin" (
    if "%ACTION%"=="" (
        echo Building legacy plugin x86...
        call "%SCRIPTDIR%src\legacy\SampSharp\build.cmd"
        if errorlevel 1 exit /b 1
        goto end
    ) else if /i "%ACTION%"=="publish" (
        echo Building and publishing legacy plugin x86...
        call "%SCRIPTDIR%src\legacy\SampSharp\build.cmd"
        if errorlevel 1 exit /b 1
        call "%SCRIPTDIR%src\legacy\SampSharp\publish.cmd"
        if errorlevel 1 exit /b 1
        goto end
    ) else (
        goto usage
    )
)

if /i "%TARGET%"=="legacy-libraries" (
    if "%ACTION%"=="" (
        echo Building legacy C# libraries...
        call :build_legacy_libraries
        if errorlevel 1 exit /b 1
        goto end
    ) else if /i "%ACTION%"=="publish" (
        echo Building and packing legacy C# libraries...
        call :pack_legacy_libraries
        if errorlevel 1 exit /b 1
        goto end
    ) else (
        goto usage
    )
)

if /i "%TARGET%"=="component" (
    if "%ACTION%"=="" (
        echo Building open.mp component...
        call "%SCRIPTDIR%src\sampsharp-component\build.cmd" %COMPONENT_ARCH%
        if errorlevel 1 exit /b 1
        goto end
    ) else if /i "%ACTION%"=="publish" (
        echo Building and publishing open.mp component...
        call "%SCRIPTDIR%src\sampsharp-component\build.cmd" %COMPONENT_ARCH%
        if errorlevel 1 exit /b 1
        call "%SCRIPTDIR%src\sampsharp-component\publish.cmd" %COMPONENT_ARCH%
        if errorlevel 1 exit /b 1
        goto end
    ) else (
        goto usage
    )
)

if /i "%TARGET%"=="component-libraries" set "TARGET=libraries"

if /i "%TARGET%"=="libraries" (
    if "%ACTION%"=="" (
        echo Building C# libraries...
        call :build_component_libraries
        if errorlevel 1 exit /b 1
        goto end
    ) else if /i "%ACTION%"=="test" (
        echo Testing C# libraries...
        call :test_component_libraries
        if errorlevel 1 exit /b 1
        goto end
    ) else if /i "%ACTION%"=="publish" (
        echo Building and packing C# libraries...
        call :pack_component_libraries
        if errorlevel 1 exit /b 1
        goto end
    ) else (
        goto usage
    )
)

if /i "%TARGET%"=="server" (
    if not "%ACTION%"=="" goto usage
    call :download_server
    if errorlevel 1 exit /b 1
    goto end
)

if /i "%TARGET%"=="clean" (
    echo Cleaning build directory...
    if exist "%SCRIPTDIR%build" (
        rmdir /s /q "%SCRIPTDIR%build"
        mkdir "%SCRIPTDIR%build"
    )
    echo Build directory cleaned.
    goto end
)

echo Invalid target: %TARGET%
goto usage

:usage
echo.
echo Usage:
echo   build.cmd legacy-plugin           - Build legacy x86 plugin
echo   build.cmd legacy-plugin publish   - Build and publish legacy x86 plugin
echo   build.cmd legacy-libraries        - Build legacy C# libraries
echo   build.cmd legacy-libraries publish - Build and pack legacy C# libraries
echo   build.cmd component               - Build open.mp component
echo   build.cmd component publish       - Build and publish open.mp component
echo   build.cmd libraries                  - Build C# libraries
echo   build.cmd libraries test             - Test C# libraries
echo   build.cmd libraries publish          - Build and pack C# libraries
echo   build.cmd server                  - Download the open.mp server for the test game modes
echo   build.cmd clean                   - Delete build directory contents
echo.
echo Options:
echo   --no-build            - Skip the build step for tests
echo   --x86                 - Build the open.mp component, or download the server, for 32-bit x86 instead of x64
echo   --version^=<version^>   - Set the CI package version
exit /b 1

:download_server
:: The version and checksums are shared with .github\scripts\download-openmp-server.sh
for /f "usebackq eol=# tokens=1,2 delims==" %%a in ("%SCRIPTDIR%openmp-server.env") do set "%%a=%%b"

if "%COMPONENT_ARCH%"=="x86" (
    set "SERVER_DIR=%SCRIPTDIR%build\openmp-server-x86"
    set "ARCHIVE_NAME=open.mp-win-x86.zip"
    set "REPOSITORY=openmultiplayer/open.mp"
    set "SHA256=!OPENMP_SHA256_WINDOWS_X86!"
) else (
    set "SERVER_DIR=%SCRIPTDIR%build\openmp-server"
    set "ARCHIVE_NAME=open.mp-win-x64-!OPENMP_VERSION!.zip"
    set "REPOSITORY=SampSharp/openmultiplayer-x64-builds"
    set "SHA256=!OPENMP_SHA256_WINDOWS!"
)

set "INSTALLED="
if exist "!SERVER_DIR!\omp-server.exe" if exist "!SERVER_DIR!\.version" set /p INSTALLED=<"!SERVER_DIR!\.version"
if "!INSTALLED!"=="!OPENMP_VERSION!" (
    echo open.mp server !OPENMP_VERSION! is already in !SERVER_DIR!
    exit /b 0
)

set "ARCHIVES=%SCRIPTDIR%build\openmp-download\archives"
set "ARCHIVE=!ARCHIVES!\!OPENMP_VERSION!-!ARCHIVE_NAME!"
if not exist "!ARCHIVES!" mkdir "!ARCHIVES!"

if not exist "!ARCHIVE!" (
    echo Downloading open.mp server !OPENMP_VERSION!...
    curl -fsSL -o "!ARCHIVE!.tmp" "https://github.com/!REPOSITORY!/releases/download/!OPENMP_VERSION!/!ARCHIVE_NAME!"
    if errorlevel 1 exit /b 1
    move /y "!ARCHIVE!.tmp" "!ARCHIVE!" >nul
)

set "ACTUAL="
for /f "skip=1 delims=" %%h in ('certutil -hashfile "!ARCHIVE!" SHA256') do if not defined ACTUAL set "ACTUAL=%%h"
if /i not "!ACTUAL: =!"=="!SHA256!" (
    echo The checksum of !ARCHIVE! does not match openmp-server.env; the file has been removed.
    del "!ARCHIVE!"
    exit /b 1
)

if exist "!SERVER_DIR!" rmdir /s /q "!SERVER_DIR!"
if exist "!SERVER_DIR!" (
    echo Could not remove !SERVER_DIR!. Is the server still running?
    exit /b 1
)
mkdir "!SERVER_DIR!"

:: The archive has a single folder which contains the server. The tar of Windows reads zip files.
"%SystemRoot%\System32\tar.exe" -xf "!ARCHIVE!" --strip-components=1 -C "!SERVER_DIR!"
if errorlevel 1 exit /b 1
>"!SERVER_DIR!\.version" echo !OPENMP_VERSION!

echo open.mp server !OPENMP_VERSION! is in !SERVER_DIR!
exit /b 0

:build_legacy_libraries
cd /d "%SCRIPTDIR%src\legacy"
echo.
echo Building C# libraries...
if defined CI_VERSION (
    dotnet build SampSharp.Legacy.slnx -c Release "/p:CiVersion=%CI_VERSION%"
) else (
    dotnet build SampSharp.Legacy.slnx -c Release
)
if errorlevel 1 exit /b 1
exit /b 0

:pack_legacy_libraries
cd /d "%SCRIPTDIR%src\legacy"
echo.
echo Packing C# libraries...
if defined CI_VERSION (
    dotnet pack SampSharp.Legacy.slnx -c Release "/p:CiVersion=%CI_VERSION%"
) else (
    dotnet pack SampSharp.Legacy.slnx -c Release
)
if errorlevel 1 exit /b 1
echo.
echo NuGet packages created in: %SCRIPTDIR%build\artifacts\packages
exit /b 0

:build_component_libraries
cd /d "%SCRIPTDIR%"
echo.
echo Building C# libraries...
if defined CI_VERSION (
    dotnet build SampSharp.slnx -c Release "/p:CiVersion=%CI_VERSION%"
) else (
    dotnet build SampSharp.slnx -c Release
)
if errorlevel 1 exit /b 1
exit /b 0

:test_component_libraries
cd /d "%SCRIPTDIR%"
set "RESULTSDIR=%SCRIPTDIR%build\test-results\libraries"
if not exist "%RESULTSDIR%" mkdir "%RESULTSDIR%"
echo.
echo Testing C# libraries...
if defined CI_VERSION (
    dotnet test SampSharp.slnx -c Release %NO_BUILD_ARG% --results-directory "%RESULTSDIR%" --logger "trx;LogFilePrefix=libraries" "/p:CiVersion=%CI_VERSION%"
) else (
    dotnet test SampSharp.slnx -c Release %NO_BUILD_ARG% --results-directory "%RESULTSDIR%" --logger "trx;LogFilePrefix=libraries"
)
if errorlevel 1 exit /b 1
exit /b 0

:pack_component_libraries
cd /d "%SCRIPTDIR%"
echo.
echo Packing C# libraries...
if defined CI_VERSION (
    dotnet pack SampSharp.slnx -c Release "/p:CiVersion=%CI_VERSION%"
) else (
    dotnet pack SampSharp.slnx -c Release
)
if errorlevel 1 exit /b 1
echo.
echo NuGet packages created in: %SCRIPTDIR%build\artifacts\packages
exit /b 0

:end
echo Build complete.
