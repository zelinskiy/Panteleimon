using Panteleimon.Domain.Errors;

namespace Panteleimon.Domain.Owners;

public static class OwnerErrors
{
    public static Failure NameTaken { get; } =
        Failures.AlreadyExists("An owner with this name already exists.");

    public static Failure NotFound { get; } = Failures.NotFound("Owner was not found.");
}