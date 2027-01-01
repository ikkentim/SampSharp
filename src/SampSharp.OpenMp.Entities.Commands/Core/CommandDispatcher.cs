using Microsoft.Extensions.DependencyInjection;

namespace SampSharp.Entities.SAMP.Commands;

/// <summary>
/// Core command dispatcher. Handles parsing command input and matching to registered commands.
/// Used by both PlayerCommandService and ConsoleCommandService.
/// </summary>
internal class CommandDispatcher(IUnhandledExceptionHandler unhandledExceptionHandler)
{
    /// <summary>
    /// Dispatches a command from input with full overload matching and permission checking.
    /// </summary>
    /// <param name="registry">The command registry containing all registered commands.</param>
    /// <param name="services">The service provider for DI and permission checking.</param>
    /// <param name="input">The input span to parse (without leading / for player commands).</param>
    /// <param name="prefixArgs">Prefix arguments (e.g., [EntityId] for player commands, [ConsoleCommandDispatchContext] for console commands).</param>
    /// <param name="permissionCheckers">Optional permission checkers, in order of precedence (for player commands only).</param>
    /// <returns>The dispatch result.</returns>
    public DispatchResult Dispatch(CommandRegistry registry, IServiceProvider services, StringSpan input, object[] prefixArgs, IReadOnlyList<IPermissionChecker>? permissionCheckers = null)
    {
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(services);

        input = input.TrimStart();

        if (input.Length == 0)
        {
            return DispatchResult.CreateNotFound();
        }

        // Save position before lookup so we can reconstruct the used command name
        var beforeLookup = input;

        // Advance 'input' past the consumed command path words
        var overloads = registry.FindCommands(ref input);
        if (overloads == null)
        {
            return DispatchResult.CreateNotFound();
        }

        // The used command name is the portion consumed during lookup (trim trailing whitespace)
        var usedCommandName = beforeLookup.Take(beforeLookup.Length - input.Length).TrimEnd().ToString();

        // Remaining args start after any leading whitespace that follows the command name
        var remainingArgs = input.TrimStart();

        // Try to match parameters for each overload
        var bestMatch = FindBestOverload(overloads, remainingArgs, services);

        // Check component requirements and permissions
        if (bestMatch.overload is not null &&
            prefixArgs is [EntityId entityId, ..] &&
            !PermissionCheck(services, prefixArgs, permissionCheckers, bestMatch.overload, bestMatch.parsedArguments, entityId))
        {
            var result = DispatchResult.CreatePermissionDenied();
            result.CommandOverload = bestMatch.overload;
            result.AllOverloads = overloads;
            result.UsedCommandName = usedCommandName;
            return result;
        }

        if (bestMatch.matched)
        {
            // Successfully matched this overload
            var result = DispatchResult.CreateSuccess();
            result.CommandOverload = bestMatch.overload;
            result.AllOverloads = overloads;
            result.UsedCommandName = usedCommandName;
            result.ParsedArguments = bestMatch.parsedArguments;
            return result;
        }

        // No overload matched. The usage is only shown for the overloads which the player may invoke.
        var allowedOverloads = overloads;
        if (prefixArgs is [EntityId player, ..])
        {
            // There are no parsed arguments, so only the requirements of the player itself can be checked
            allowedOverloads = overloads
                .Where(overload => PermissionCheck(services, prefixArgs, permissionCheckers, overload,
                    Enumerable.Repeat<object?>(EntityId.Empty, overload.ParsedParameters.Length).ToArray(), player))
                .ToArray();

            if (allowedOverloads.Count == 0)
            {
                var denied = DispatchResult.CreatePermissionDenied();
                denied.CommandOverload = overloads[0];
                denied.AllOverloads = overloads;
                denied.UsedCommandName = usedCommandName;
                return denied;
            }
        }

        var invalid = DispatchResult.CreateInvalidArguments();
        invalid.AllOverloads = allowedOverloads;
        invalid.UsedCommandName = usedCommandName;
        return invalid;
    }

    private static bool PermissionCheck(IServiceProvider services, object[] prefixArgs, IReadOnlyList<IPermissionChecker>? permissionCheckers, CommandDefinition overload,
        object?[]? parsedArguments, EntityId entityId)
    {
        var entityManager = services.GetRequiredService<IEntityManager>();
        if (!overload.CompiledComponentMatcher(prefixArgs, parsedArguments ?? [], entityManager))
        {
            return false;
        }

        var playerComponent = entityManager.GetComponent<Player>(entityId);
        if (permissionCheckers is null || playerComponent == null)
        {
            return true;
        }

        foreach (var permissionChecker in permissionCheckers)
        {
            if (permissionChecker.HasPermission(playerComponent, overload) is { } allowed)
            {
                return allowed;
            }
        }

        return true;
    }

    /// <summary>
    /// Finds the best matching overload for the given arguments.
    /// </summary>
    private (bool matched, CommandDefinition? overload, object?[]? parsedArguments) FindBestOverload(IReadOnlyList<CommandDefinition> overloads, StringSpan remainingArgs,
        IServiceProvider services)
    {
        var bestMatch = (matched: false, overload: (CommandDefinition?)null, parsedArguments: (object?[]?)null);

        foreach (var overload in overloads)
        {
            var matchResult = TryMatchParameters(overload, remainingArgs, services);
            if (matchResult.matched)
            {
                bestMatch = (true, overload, matchResult.parsedArguments);
                break; // First matching overload wins; caller registers overloads in preferred order
            }
        }

        return bestMatch;
    }

    /// <summary>
    /// Tries to match the remaining arguments against the overload's parameters.
    /// </summary>
    private (bool matched, object?[]? parsedArguments) TryMatchParameters(CommandDefinition overload, StringSpan remainingArgs,
        IServiceProvider services)
    {
        var parameters = overload.ParsedParameters;

        // If no parameters, succeed only when there are no remaining args
        if (parameters.Length == 0)
        {
            return (remainingArgs.TrimStart().Length == 0, []);
        }

        // Try to parse all parameters
        var remaining = remainingArgs;
        var parsedValues = new List<object?>();

        foreach (var param in parameters)
        {
            try
            {
                if (param.Parser.TryParse(services, ref remaining, out var value))
                {
                    parsedValues.Add(value);
                }
                else if (param.IsRequired)
                {
                    return (false, null);
                }
                else
                {
                    // Optional parameter - only use default when there is no remaining input
                    if (remaining.TrimStart().Length > 0)
                    {
                        // There is remaining input that could not be parsed - fail this overload
                        return (false, null);
                    }

                    parsedValues.Add(param.DefaultValue);
                }
            }
            catch (Exception ex)
            {
                // A parser reports invalid input by returning false, so an exception is a fault which must not go unnoticed.
                // The input is still treated as invalid.
                unhandledExceptionHandler.Handle("command-parser", ex);

                if (param.IsRequired)
                {
                    return (false, null);
                }

                if (remaining.TrimStart().Length > 0)
                {
                    return (false, null);
                }

                parsedValues.Add(param.DefaultValue);
            }
        }

        // Reject overloads that have unconsumed trailing input
        if (remaining.TrimStart().Length > 0)
        {
            return (false, null);
        }

        return (true, parsedValues.ToArray());
    }
}
