using System.ComponentModel.DataAnnotations;

using CSharpFunctionalExtensions;

using Panteleimon.Domain.Errors;
using Panteleimon.Domain.Attributes;

namespace Panteleimon.Domain.Owners;


public interface ICreateOwnerInput
{
    public string? Name { get; }
}

public sealed class Owner: ICreateOwnerInput
{
    public const int NameMaxLength = 250;

    public OwnerId Id { get; private set; }

    [Unique]
    [Required, StringLength(NameMaxLength, MinimumLength = 1)]
    public string Name { get; private set; } = string.Empty;

    private Owner() { } // EF

    /// <summary>Errors are relative to the input: a string. The caller decides where that string sits.</summary>
    public static Result<Owner, Errors<string>> Create(ICreateOwnerInput input)
    {
        var normalized = input.Name?.Trim() ?? string.Empty;

        if (normalized.Length == 0)
            return Errors<string>.Of(Failures.TextEmpty()).Fail<Owner>();

        if (normalized.Length > NameMaxLength)
            return Errors<string>.Of(Failures.TextTooLong(NameMaxLength)).Fail<Owner>();

        return Result.Success<Owner, Errors<string>>(
            new Owner { Id = OwnerId.From(Guid.CreateVersion7()), Name = normalized });
    }
}

