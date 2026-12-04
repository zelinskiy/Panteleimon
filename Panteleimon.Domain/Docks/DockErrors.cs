using Panteleimon.Domain.Errors;

namespace Panteleimon.Domain.Docks;

public static class DockErrors
{
    public static Failure NotFound { get; } = Failures.NotFound("Dock was not found.");
}
