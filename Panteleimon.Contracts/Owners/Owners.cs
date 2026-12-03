using System.ComponentModel.DataAnnotations;
using Panteleimon.Domain.Errors;
using Panteleimon.Domain.Owners;

namespace Panteleimon.Contracts.Owners;

// DataAnnotations give Blazor's EditForm validation for free; the server re-checks in Owner.Create.
// [ErrorShape] makes the generator emit CreateOwnerRequestPaths (Name<TRoot>() etc.) in this namespace.
[ErrorShape]
public sealed record CreateOwnerRequest: ICreateOwnerInput
{
    [Required, StringLength(Owner.NameMaxLength)]
    public string? Name { get; init; }
}

public sealed record CreateOwnerResponse(OwnerId Id);

public sealed record OwnerResponse(OwnerId Id, string Name);