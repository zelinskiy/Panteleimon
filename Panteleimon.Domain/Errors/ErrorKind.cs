namespace Panteleimon.Domain.Errors;

// Closed sum types: only this file can add cases. A wrapper has one property, `Inner`;
// a leaf has context properties. That convention drives the wire format.
public abstract record ErrorKind
{
    private ErrorKind() { }

    public sealed record Validation(ValidationKind Inner) : ErrorKind;
    public sealed record Conflict(ConflictKind Inner) : ErrorKind;
    public sealed record NotFound : ErrorKind;
}

public abstract record ValidationKind
{
    private ValidationKind() { }

    public sealed record Text(TextError Inner) : ValidationKind;
    public sealed record Invalid : ValidationKind; // framework-reported, no structure
}

public abstract record TextError
{
    private TextError() { }

    public sealed record Empty : TextError;
    public sealed record TooShort(int Min) : TextError;
    public sealed record TooLong(int Max) : TextError;
}

public abstract record ConflictKind
{
    private ConflictKind() { }

    public sealed record AlreadyExists : ConflictKind;
}