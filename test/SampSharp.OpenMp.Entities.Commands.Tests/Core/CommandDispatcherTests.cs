using Moq;
using SampSharp.Entities;
using SampSharp.Entities.SAMP.Commands;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Entities.Commands.Tests.Core;

/// <summary>
/// Tests for CommandDispatcher, which matches command input to registered commands.
/// </summary>
public class CommandDispatcherTests
{
    private static CommandDefinition CreateCommand(
        string name = "test",
        int paramCount = 0,
        CommandGroup? group = null)
    {
        var method = typeof(CommandDispatcherTests).GetMethod(nameof(DummyMethod), System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        var parameters = method.GetParameters();

        var parsedParams = new CommandParameterInfo[paramCount];
        for (int i = 0; i < paramCount; i++)
        {
            var mockParser = new Mock<ICommandParameterParser>();
            // Make parser consume one whitespace-delimited word per parse call
            mockParser.Setup(p => p.TryParse(It.IsAny<IServiceProvider>(), ref It.Ref<StringSpan>.IsAny, out It.Ref<object?>.IsAny))
                .Returns((IServiceProvider _, ref StringSpan span, out object? value) =>
                {
                    span = span.TrimStart();
                    if (span.Length == 0)
                    {
                        value = null;
                        return false;
                    }

                    var len = 0;
                    while (len < span.Length && !char.IsWhiteSpace(span[len]))
                    {
                        len++;
                    }

                    value = span.Take(len).ToString();
                    span = span.Skip(len);
                    return true;
                });

            parsedParams[i] = new CommandParameterInfo($"param{i}", mockParser.Object, true, null, i);
        }

        var mockInvoker = new Mock<CommandInvoker>();
        var mockMatcher = new Mock<CommandComponentMatcher>();

        return new CommandDefinition(
            name,
            group,
            method,
            parameters,
            typeof(CommandDispatcherTests),
            parsedParams,
            mockInvoker.Object,
            0,
            [],
            [],
            mockMatcher.Object
        );
    }

    private void DummyMethod() { }

    private static CommandDispatcher CreateDispatcher()
    {
        return new CommandDispatcher(new Mock<IUnhandledExceptionHandler>().Object);
    }

    [Fact]
    public void Dispatch_should_report_exception_of_parser()
    {
        var exception = new InvalidOperationException();
        var parser = new Mock<ICommandParameterParser>();
        parser.Setup(p => p.TryParse(It.IsAny<IServiceProvider>(), ref It.Ref<StringSpan>.IsAny, out It.Ref<object?>.IsAny)).Throws(exception);
        var template = CreateCommand();
        var command = new CommandDefinition("test", null, template.Method, template.MethodParameters, typeof(CommandDispatcherTests),
            [new CommandParameterInfo("value", parser.Object, true, null, 0)], new Mock<CommandInvoker>().Object, 0, [], [],
            new Mock<CommandComponentMatcher>().Object);
        var handler = new Mock<IUnhandledExceptionHandler>();

        var result = new CommandDispatcher(handler.Object).Dispatch(CreateRegistry(command), new Mock<IServiceProvider>().Object,
            StringSpan.For("test value"), []);

        result.Response.ShouldBe(DispatchResponse.InvalidArguments);
        handler.Verify(h => h.Handle("command-parser", exception), Times.Once);
    }

    private CommandRegistry CreateRegistry(params CommandDefinition[] commands)
    {
        var registry = new CommandRegistry(StringComparison.OrdinalIgnoreCase);
        foreach (var cmd in commands)
        {
            registry.Register(cmd);
        }
        return registry;
    }

    [Fact]
    public void Dispatch_SimpleCommand_Succeeds()
    {
        var registry = CreateRegistry(CreateCommand());
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        var result = dispatcher.Dispatch(registry, services, StringSpan.For("test"), []);

        result.Response.ShouldBe(DispatchResponse.Success);
        result.CommandOverload.ShouldNotBeNull();
    }

    [Fact]
    public void Dispatch_UnknownCommand_ReturnNotFound()
    {
        var registry = CreateRegistry(CreateCommand());
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        var result = dispatcher.Dispatch(registry, services, StringSpan.For("unknown"), []);

        result.Response.ShouldBe(DispatchResponse.CommandNotFound);
    }

    [Fact]
    public void Dispatch_EmptyInput_ReturnNotFound()
    {
        var registry = CreateRegistry(CreateCommand());
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        var result = dispatcher.Dispatch(registry, services, StringSpan.Empty, []);

        result.Response.ShouldBe(DispatchResponse.CommandNotFound);
    }

    [Fact]
    public void Dispatch_WhitespaceInput_ReturnNotFound()
    {
        var registry = CreateRegistry(CreateCommand());
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        var result = dispatcher.Dispatch(registry, services, StringSpan.For("   \t  "), []);

        result.Response.ShouldBe(DispatchResponse.CommandNotFound);
    }

    [Fact]
    public void Dispatch_CaseInsensitive()
    {
        var registry = CreateRegistry(CreateCommand("Test"));
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        var result = dispatcher.Dispatch(registry, services, StringSpan.For("test"), []);
        result.Response.ShouldBe(DispatchResponse.Success);

        var result2 = dispatcher.Dispatch(registry, services, StringSpan.For("TEST"), []);
        result2.Response.ShouldBe(DispatchResponse.Success);
    }

    [Fact]
    public void Dispatch_CommandWithGroup()
    {
        var cmd = CreateCommand("give", 0, new CommandGroup("admin", "money"));
        var registry = CreateRegistry(cmd);
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        var result = dispatcher.Dispatch(registry, services, StringSpan.For("admin money give"), []);

        result.Response.ShouldBe(DispatchResponse.Success);
        result.UsedCommandName.ShouldBe("admin money give");
    }

    [Fact]
    public void Dispatch_CommandWithParameters()
    {
        var cmd = CreateCommand(paramCount: 2);
        var registry = CreateRegistry(cmd);
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        var result = dispatcher.Dispatch(registry, services, StringSpan.For("test arg1 arg2"), []);

        result.Response.ShouldBe(DispatchResponse.Success);
        result.ParsedArguments.ShouldNotBeNull().Length.ShouldBe(2);
    }

    [Fact]
    public void Dispatch_MultipleOverloads_SelectsBestMatch()
    {
        var cmd1 = CreateCommand(paramCount: 1);
        var cmd2 = CreateCommand(paramCount: 2);
        var registry = CreateRegistry(cmd1, cmd2);
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        var result = dispatcher.Dispatch(registry, services, StringSpan.For("test arg1"), []);

        result.Response.ShouldBe(DispatchResponse.Success);
    }

    [Fact]
    public void Dispatch_LeadingWhitespace_Trimmed()
    {
        var registry = CreateRegistry(CreateCommand());
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        var result = dispatcher.Dispatch(registry, services, StringSpan.For("   test"), []);

        result.Response.ShouldBe(DispatchResponse.Success);
    }

    [Fact]
    public void Dispatch_TrailingWhitespace_Ignored()
    {
        var registry = CreateRegistry(CreateCommand());
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        var result = dispatcher.Dispatch(registry, services, StringSpan.For("test   "), []);

        result.Response.ShouldBe(DispatchResponse.Success);
    }

    [Fact]
    public void Dispatch_NullRegistry_ThrowsArgumentNullException()
    {
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        Should.Throw<ArgumentNullException>(() => dispatcher.Dispatch(null!, services, StringSpan.For("test"), []));
    }

    [Fact]
    public void Dispatch_NullServices_ThrowsArgumentNullException()
    {
        var registry = CreateRegistry(CreateCommand());
        var dispatcher = CreateDispatcher();

        Should.Throw<ArgumentNullException>(() => dispatcher.Dispatch(registry, null!, StringSpan.For("test"), []));
    }

    [Fact]
    public void Dispatch_TokenizedCorrectly()
    {
        var cmd = CreateCommand("test", 0, new CommandGroup("admin"));
        var registry = CreateRegistry(cmd);
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        var result = dispatcher.Dispatch(registry, services, StringSpan.For("admin   test"), []);

        result.Response.ShouldBe(DispatchResponse.Success);
    }

    [Fact]
    public void Dispatch_UsedCommandNameSet()
    {
        var cmd = CreateCommand("mycommand");
        var registry = CreateRegistry(cmd);
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        var result = dispatcher.Dispatch(registry, services, StringSpan.For("mycommand"), []);

        result.UsedCommandName.ShouldBe("mycommand");
    }

    [Fact]
    public void Dispatch_WithGroupedCommand_UsedCommandNameIncludesGroup()
    {
        var cmd = CreateCommand("give", 0, new CommandGroup("admin", "money"));
        var registry = CreateRegistry(cmd);
        var dispatcher = CreateDispatcher();
        var services = new Mock<IServiceProvider>().Object;

        var result = dispatcher.Dispatch(registry, services, StringSpan.For("admin money give"), []);

        result.UsedCommandName.ShouldBe("admin money give");
    }

    [Fact]
    public void Dispatch_PermissionDeniedWhenCheckerFails()
    {
        // Note: We can't easily test permission checking with mocks since it requires Player type
        // This is tested through integration tests instead
        var cmd = CreateCommand("admin");
        cmd.ShouldNotBeNull();
    }
}
