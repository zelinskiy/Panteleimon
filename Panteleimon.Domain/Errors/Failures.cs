using System.Numerics;

namespace Panteleimon.Domain.Errors;

public static class Failures
{
    public static Failure TextEmpty() => new(
        new ErrorKind.Validation(new ValidationKind.Text(new TextError.Empty())),
        "Must not be empty.");

    public static Failure TextTooLong(int max) => new(
        new ErrorKind.Validation(new ValidationKind.Text(new TextError.TooLong(max))),
        $"Must not exceed {max} characters.");

    public static Failure OutOfRange<T>(T min, T max) where T: INumber<T> => new(
        new ErrorKind.Validation(
            new ValidationKind.Numerical<T>(
                new NumericalError<T>.OutOfRange(min, max))), 
        $"Value must fit [{min}, {max}] range.");

    public static Failure Invalid(string message) =>
        new(new ErrorKind.Validation(new ValidationKind.Invalid()), message);

    public static Failure AlreadyExists(string message) =>
        new(new ErrorKind.Conflict(new ConflictKind.AlreadyExists()), message);

    public static Failure NotFound(string message) =>
        new(new ErrorKind.NotFound(), message);

    public static Failure TooFewPoints(int min) => new(
        new ErrorKind.Validation(new ValidationKind.Invalid()),
        $"At least {min} distinct points are required.");

    public static Failure TooFewElements(int min) => new(
        new ErrorKind.Validation(new ValidationKind.Invalid()),
        $"Must contain at least {min} items.");
}