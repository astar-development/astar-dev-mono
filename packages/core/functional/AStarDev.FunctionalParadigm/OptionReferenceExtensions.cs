namespace AStarDev.FunctionalParadigm;

/// <summary>Operators on an <see cref="Option{T}" /> of a reference type.</summary>
/// <remarks>Separate from <see cref="OptionExtensions" /> because its value-type <c>ToNullable</c> has the same signature.</remarks>
public static class OptionReferenceExtensions
{
    extension<T>(Option<T> option) where T : class
    {
        /// <summary>Converts an <see cref="Option{T}" /> of a reference type to the value, or <see langword="null" /> when absent.</summary>
        public T? ToNullable() => option is Option<T>.Some some ? some.Value : null;
    }
}
