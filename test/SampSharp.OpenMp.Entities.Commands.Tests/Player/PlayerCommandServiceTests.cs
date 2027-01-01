using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using SampSharp.Entities;
using SampSharp.Entities.SAMP;
using SampSharp.Entities.SAMP.Commands;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Entities.Commands.Tests.Services;

public class PlayerCommandServiceTests
{
    private const int NoOpinion = 0;
    private const int Allow = 1;
    private const int Deny = 2;

    private sealed class AdminComponent : Component;
    private sealed class NullableParameterCommandSystem : ISystem
    {
        public static int? LastMoney { get; private set; }

        [PlayerCommand]
        public void Money(Player player, int? money = null)
        {
            LastMoney = money;
        }

        public static void Reset()
        {
            LastMoney = null;
        }
    }

    private sealed class BanCommandSystem : ISystem
    {
        [PlayerCommand]
        public void Ban(Player player, int target)
        {
        }

        [PlayerCommand]
        public void Ban(Player player, int target, int days)
        {
        }

        [PlayerCommand]
        public void Kick(AdminComponent player, int target)
        {
        }
    }

    private sealed class ComponentRestrictedCommandSystem : ISystem
    {
        [PlayerCommand]
        public void Test(AdminComponent player)
        {
        }
    }
    [Fact]
    public void Invoke_ComponentMismatch_SendsPermissionDenied()
    {
        var playerEntity = EntityId.NewEntityId();
        var playerComponent = (SampSharp.Entities.SAMP.Player)RuntimeHelpers.GetUninitializedObject(typeof(SampSharp.Entities.SAMP.Player));

        var entityManager = new Mock<IEntityManager>();
        entityManager.Setup(m => m.GetComponent<SampSharp.Entities.SAMP.Player>(playerEntity)).Returns(playerComponent);
        entityManager.Setup(m => m.GetComponent<AdminComponent>(playerEntity)).Returns((AdminComponent?)null);

        var systemRegistry = new Mock<ISystemRegistry>();
        systemRegistry.Setup(r => r.GetSystemTypes()).Returns(new ReadOnlyMemory<Type>([typeof(ComponentRestrictedCommandSystem)]));

        var messageService = new Mock<IPlayerCommandMessageService>();
        messageService.Setup(m => m.SendPermissionDenied(playerComponent, It.IsAny<CommandDefinition>())).Returns(true);

        var services = new Mock<IServiceProvider>();
        services.Setup(s => s.GetService(typeof(IEntityManager))).Returns(entityManager.Object);

        var service = new PlayerCommandService(
            entityManager.Object,
            systemRegistry.Object,
            messageService.Object,
            [],
            new Mock<IUnhandledExceptionHandler>().Object,
            new DefaultCommandParameterParserFactory(),
            Options.Create(new PlayerCommandServiceOptions()),
            NullLoggerFactory.Instance);

        var result = service.Invoke(services.Object, playerEntity, "/test");

        result.ShouldBeTrue();
        messageService.Verify(m => m.SendPermissionDenied(playerComponent, It.IsAny<CommandDefinition>()), Times.Once);
        messageService.Verify(m => m.SendCommandNotFound(It.IsAny<SampSharp.Entities.SAMP.Player>(), It.IsAny<string>()), Times.Never);
    }

    [Theory]
    [InlineData(new int[0], true)]
    [InlineData(new[] { NoOpinion }, true)]
    [InlineData(new[] { NoOpinion, NoOpinion }, true)]
    [InlineData(new[] { Allow }, true)]
    [InlineData(new[] { Deny }, false)]
    [InlineData(new[] { NoOpinion, Deny }, false)]
    [InlineData(new[] { NoOpinion, Allow }, true)]
    [InlineData(new[] { Allow, Deny }, true)]
    [InlineData(new[] { Deny, Allow }, false)]
    public void Invoke_should_follow_first_permission_checker_with_an_opinion(int[] answers, bool expectExecuted)
    {
        NullableParameterCommandSystem.Reset();
        var checkers = answers.Select(answer =>
        {
            var checker = new Mock<IPermissionChecker>();
            checker.Setup(p => p.HasPermission(It.IsAny<SampSharp.Entities.SAMP.Player>(), It.IsAny<CommandDefinition>()))
                .Returns(answer == NoOpinion ? null : answer == Allow);
            return checker.Object;
        }).ToArray();
        var (service, services, playerEntity) = CreateNullableCommandService(checkers);

        service.Invoke(services, playerEntity, "/money 123");

        NullableParameterCommandSystem.LastMoney.ShouldBe(expectExecuted ? 123 : null);
    }

    [Fact]
    public void Invoke_NullableIntArgument_ExecutesWithParsedValue()
    {
        NullableParameterCommandSystem.Reset();
        var (service, services, playerEntity) = CreateNullableCommandService();
        var result = service.Invoke(services, playerEntity, "/money 123");

        result.ShouldBeTrue();
        NullableParameterCommandSystem.LastMoney.ShouldBe(123);
    }

    [Fact]
    public void Invoke_NullableIntArgumentMissing_ExecutesWithNullDefault()
    {
        NullableParameterCommandSystem.Reset();
        var (service, services, playerEntity) = CreateNullableCommandService();
        var result = service.Invoke(services, playerEntity, "/money");

        result.ShouldBeTrue();
        NullableParameterCommandSystem.LastMoney.ShouldBeNull();
    }

    private static (PlayerCommandService service, IServiceProvider services, EntityId playerEntity) CreateNullableCommandService(params IPermissionChecker[] permissionCheckers)
    {
        var playerEntity = EntityId.NewEntityId();
        var playerComponent = (SampSharp.Entities.SAMP.Player)RuntimeHelpers.GetUninitializedObject(typeof(SampSharp.Entities.SAMP.Player));

        var entityManager = new Mock<IEntityManager>();
        entityManager.Setup(m => m.GetComponent<SampSharp.Entities.SAMP.Player>(playerEntity)).Returns(playerComponent);

        var systemRegistry = new Mock<ISystemRegistry>();
        systemRegistry.Setup(r => r.GetSystemTypes()).Returns(new ReadOnlyMemory<Type>([typeof(NullableParameterCommandSystem)]));

        var messageService = new Mock<IPlayerCommandMessageService>();

        var services = new Mock<IServiceProvider>();
        services.Setup(s => s.GetService(typeof(IEntityManager))).Returns(entityManager.Object);
        services.Setup(s => s.GetService(typeof(NullableParameterCommandSystem))).Returns(new NullableParameterCommandSystem());

        var service = new PlayerCommandService(
            entityManager.Object,
            systemRegistry.Object,
            messageService.Object,
            permissionCheckers,
            new Mock<IUnhandledExceptionHandler>().Object,
            new DefaultCommandParameterParserFactory(),
            Options.Create(new PlayerCommandServiceOptions()),
            NullLoggerFactory.Instance);

        return (service, services.Object, playerEntity);
    }

    [Fact]
    public void Invoke_should_send_permission_denied_for_invalid_arguments_without_permission()
    {
        var (service, services, playerEntity, player, messageService) = CreateBanCommandService(_ => false);

        service.Invoke(services, playerEntity, "/ban");

        messageService.Verify(m => m.SendPermissionDenied(player, It.IsAny<CommandDefinition>()), Times.Once);
        messageService.Verify(m => m.SendUsage(It.IsAny<SampSharp.Entities.SAMP.Player>(), It.IsAny<IReadOnlyList<CommandDefinition>>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public void Invoke_should_only_show_usage_of_permitted_overloads()
    {
        var (service, services, playerEntity, player, messageService) = CreateBanCommandService(command => command.ParsedParameters.Length == 1);

        service.Invoke(services, playerEntity, "/ban");

        messageService.Verify(m => m.SendUsage(player,
            It.Is<IReadOnlyList<CommandDefinition>>(o => o.Count == 1 && o[0].ParsedParameters.Length == 1), "ban"), Times.Once);
    }

    [Fact]
    public void Invoke_should_send_permission_denied_for_invalid_arguments_without_required_component()
    {
        var (service, services, playerEntity, player, messageService) = CreateBanCommandService(_ => true);

        service.Invoke(services, playerEntity, "/kick");

        messageService.Verify(m => m.SendPermissionDenied(player, It.IsAny<CommandDefinition>()), Times.Once);
    }

    private static (PlayerCommandService service, IServiceProvider services, EntityId playerEntity, SampSharp.Entities.SAMP.Player player,
        Mock<IPlayerCommandMessageService> messageService) CreateBanCommandService(Func<CommandDefinition, bool> hasPermission)
    {
        var playerEntity = EntityId.NewEntityId();
        var playerComponent = (SampSharp.Entities.SAMP.Player)RuntimeHelpers.GetUninitializedObject(typeof(SampSharp.Entities.SAMP.Player));

        var entityManager = new Mock<IEntityManager>();
        entityManager.Setup(m => m.GetComponent<SampSharp.Entities.SAMP.Player>(playerEntity)).Returns(playerComponent);

        var systemRegistry = new Mock<ISystemRegistry>();
        systemRegistry.Setup(r => r.GetSystemTypes()).Returns(new ReadOnlyMemory<Type>([typeof(BanCommandSystem)]));

        var checker = new Mock<IPermissionChecker>();
        checker.Setup(p => p.HasPermission(It.IsAny<SampSharp.Entities.SAMP.Player>(), It.IsAny<CommandDefinition>()))
            .Returns((SampSharp.Entities.SAMP.Player _, CommandDefinition command) => hasPermission(command));

        var messageService = new Mock<IPlayerCommandMessageService>();
        messageService.Setup(m => m.SendPermissionDenied(playerComponent, It.IsAny<CommandDefinition>())).Returns(true);

        var services = new Mock<IServiceProvider>();
        services.Setup(s => s.GetService(typeof(IEntityManager))).Returns(entityManager.Object);

        var service = new PlayerCommandService(
            entityManager.Object,
            systemRegistry.Object,
            messageService.Object,
            [checker.Object],
            new Mock<IUnhandledExceptionHandler>().Object,
            new DefaultCommandParameterParserFactory(),
            Options.Create(new PlayerCommandServiceOptions()),
            NullLoggerFactory.Instance);

        return (service, services.Object, playerEntity, playerComponent, messageService);
    }
}
