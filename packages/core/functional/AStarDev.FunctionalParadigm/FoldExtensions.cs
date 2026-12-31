namespace AStarDev.FunctionalParadigm;

/// <summary>Folds a sequence into one value through steps that can fail.</summary>
public static class FoldExtensions
{
    extension<T>(IEnumerable<T> items)
    {
        /// <summary>Folds the items, in order, into one value through a step that can fail. The first <see cref="Fail{TResult,TError}" /> stops the fold: later items are not visited.</summary>
        /// <param name="seed">The value before the first item; returned unchanged when there are no items.</param>
        /// <param name="step">Combines the value so far with the next item into a new value.</param>
        /// <returns>The folded value, or the first failure.</returns>
        public Result<TAcc, TError> Fold<TAcc, TError>(TAcc seed, Func<TAcc, T, Result<TAcc, TError>> step)
        {
            Result<TAcc, TError> folded = new Ok<TAcc, TError>(seed);
            foreach (var item in items)
            {
                if (folded is not Ok<TAcc, TError> ok) break;

                folded = step(ok.Value, item);
            }

            return folded;
        }

        /// <summary><c>Fold</c> with an asynchronous step, awaited one item at a time in order. The first <see cref="Fail{TResult,TError}" /> stops the fold: later steps never start.</summary>
        /// <param name="seed">The value before the first item; returned unchanged when there are no items.</param>
        /// <param name="step">Combines the value so far with the next item into a new value.</param>
        /// <returns>The folded value, or the first failure.</returns>
        public async Task<Result<TAcc, TError>> FoldAsync<TAcc, TError>(TAcc seed, Func<TAcc, T, Task<Result<TAcc, TError>>> step)
        {
            Result<TAcc, TError> folded = new Ok<TAcc, TError>(seed);
            foreach (var item in items)
            {
                if (folded is not Ok<TAcc, TError> ok) break;

                folded = await step(ok.Value, item).ConfigureAwait(false);
            }

            return folded;
        }
    }
}
