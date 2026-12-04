using Panteleimon.Domain.Errors;

namespace Panteleimon.Domain.Areas;

public static class OperationalAreaErrors
{
    public static Failure NotFound { get; } =
        Failures.NotFound("Operational area was not found.");

    public static Failure TooFewPoints(int min) =>
        Failures.TooFewPoints(min);

    public static Failure InvalidShape() =>
        Failures.Invalid("The boundary is not a valid simple polygon.");
}
