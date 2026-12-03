using System.Numerics;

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
    public sealed record Numerical<T>(NumericalError<T> Inner) : ValidationKind where T: INumber<T>;
    public sealed record Int(NumericalError<int> Inner) : ValidationKind;
    public sealed record Float(NumericalError<float> Inner) : ValidationKind;
    public sealed record Double(NumericalError<double> Inner) : ValidationKind;
    public sealed record Decimal(NumericalError<decimal> Inner) : ValidationKind;
    public sealed record Invalid : ValidationKind; // framework-reported, no structure
}

public abstract record TextError
{
    private TextError() { }

    public sealed record Empty : TextError;
    public sealed record TooShort(int Min) : TextError;
    public sealed record TooLong(int Max) : TextError;
}

public abstract record NumericalError<T> where T : INumber<T>
{
    private NumericalError() { }

    public sealed record IsZero : NumericalError<T>;
    public sealed record OutOfRange(T Min, T Max) : NumericalError<T>;
    public sealed record TooSmall(T Min) : NumericalError<T>;
    public sealed record TooBig(T Max) : NumericalError<T>;
}

public abstract record ConflictKind
{
    private ConflictKind() { }

    public sealed record AlreadyExists : ConflictKind;
}