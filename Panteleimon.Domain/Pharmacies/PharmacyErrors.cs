using Panteleimon.Domain.Errors;

namespace Panteleimon.Domain.Pharmacies;

public static class PharmacyErrors
{
    public static Failure NotFound { get; } = Failures.NotFound("Pharmacy was not found.");
}
