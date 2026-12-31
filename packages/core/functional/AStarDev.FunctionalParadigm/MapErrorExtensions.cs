namespace AStarDev.FunctionalParadigm;

/// <summary>Translates the error of a <see cref="Result{TResult,TError}" />.</summary>
public static class MapErrorExtensions
{
    extension<TResult, TError>(Result<TResult, TError> result)
    {
        /// <summary>
        /// Translates the error of a failure and passes a success through untouched. Use it where one module's errors
        /// become another's, so internal error types do not leak across the boundary.
        /// </summary>
        /// <param name="map">Runs only for a <see cref="Fail{TResult,TError}" />. An exception it throws propagates.</param>
        /// <returns>An <see cref="Ok{TResult,TError}" /> with the same value, or a <see cref="Fail{TResult,TError}" /> holding the translated error.</returns>
        public Result<TResult, TNewError> MapError<TNewError>(Func<TError, TNewError> map) =>
            result switch
            {
                Ok<TResult, TError> ok => new Ok<TResult, TNewError>(ok.Value),
                Fail<TResult, TError> fail => new Fail<TResult, TNewError>(map(fail.Error)),
                _ => throw new InvalidOperationException("Unexpected result type.")
            };
    }

    extension<TResult, TError>(Task<Result<TResult, TError>> resultTask)
    {
        /// <summary><c>MapError</c> on a task: translates the error of a failure and passes a success through.</summary>
        /// <param name="map">Runs only for a <see cref="Fail{TResult,TError}" />.</param>
        /// <returns>The translated result.</returns>
        public async Task<Result<TResult, TNewError>> MapErrorAsync<TNewError>(Func<TError, TNewError> map)
            => (await resultTask.ConfigureAwait(false)).MapError(map);
    }
}
