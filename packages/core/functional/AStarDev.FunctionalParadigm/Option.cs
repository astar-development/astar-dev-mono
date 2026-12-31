namespace AStarDev.FunctionalParadigm;

/// <summary>Factory methods for constructing <see cref="Option{T}" /> instances.</summary>
public static class Option
{
    /// <summary>Creates an <see cref="Option{T}" /> in the present state, wrapping <paramref name="value" />.</summary>
    /// <typeparam name="T">The type of the wrapped value.</typeparam>
    /// <param name="value">A non-null value.</param>
    public static Option<T> Some<T>(T value) => new Option<T>.Some(value);

    /// <summary>Creates an <see cref="Option{T}" /> in the absent state.</summary>
    /// <typeparam name="T">The type the option would have wrapped.</typeparam>
    public static Option<T> None<T>() => Option<T>.None.Instance;

    /// <summary>Creates an <see cref="Option{T}" /> from a reference that may be <see langword="null" />.</summary>
    /// <typeparam name="T">The type of the wrapped value.</typeparam>
    /// <param name="value">The value; <see langword="null" /> gives the absent state.</param>
    public static Option<T> FromNullable<T>(T? value) where T : class => value is null ? None<T>() : Some(value);

    /// <summary>Creates an <see cref="Option{T}" /> from a nullable value type.</summary>
    /// <typeparam name="T">The type of the wrapped value.</typeparam>
    /// <param name="value">The value; <see langword="null" /> gives the absent state.</param>
    public static Option<T> FromNullable<T>(T? value) where T : struct => value is { } present ? Some(present) : None<T>();
}
