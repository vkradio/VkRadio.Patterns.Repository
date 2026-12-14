using System.Runtime.CompilerServices;
using VkRadio.Patterns.Repository;

namespace VkRadio.Patterns.Guards;

public static class GuardExtensions
{
    public static IEnumerable<BaseEntity>? UniqueIds(
        this IAllowingGuardClause _,
        IEnumerable<BaseEntity>? input,
        [CallerArgumentExpression(nameof(input))] string? parameterName = null,
        string? message = null
    )
    {
        if (input is not null &&
            input.GroupBy(x => x.Id).Any(x => x.Count() > 1))
        {
            throw new ArgumentException(message ?? $"Input {parameterName} contains values with non-unique Ids.", parameterName);
        }

        return input;
    }

    public static IEnumerable<BaseEntity>? ZeroIds(
        this IForbiddingGuardClause _,
        IEnumerable<BaseEntity>? input,
        [CallerArgumentExpression(nameof(input))] string? parameterName = null,
        string? message = null
    )
    {
        if (input is not null &&
            input.Any(x => x.Id == Guid.Empty))
        {
            throw new ArgumentException(message ?? $"Input {parameterName} contains values with zero Ids.", parameterName);
        }

        return input;
    }
}
