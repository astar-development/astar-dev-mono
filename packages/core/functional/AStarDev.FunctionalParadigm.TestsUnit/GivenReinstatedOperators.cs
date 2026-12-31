namespace AStarDev.FunctionalParadigm.TestsUnit;

public sealed class GivenReinstatedOperators
{
    private static readonly int[] items = [1, 2, 3];

    [Fact]
    public void when_map_error_on_fail_then_error_is_translated() =>
        Result.Failure<int, string>("boom").MapError(error => error.Length).ShouldBe(new Fail<int, int>(4));

    [Fact]
    public void when_map_error_on_ok_then_value_passes_through() =>
        Result.Success<int, string>(7).MapError(error => error.Length).ShouldBe(new Ok<int, int>(7));

    [Fact]
    public async Task when_map_error_async_on_fail_task_then_error_is_translated() =>
        (await Task.FromResult(Result.Failure<int, string>("boom")).MapErrorAsync(error => error.Length)).ShouldBe(new Fail<int, int>(4));

    [Fact]
    public void when_fold_over_ok_steps_then_accumulates() =>
        items.Fold(0, (sum, item) => Result.Success<int, string>(sum + item)).ShouldBe(new Ok<int, string>(6));

    [Fact]
    public void when_fold_step_fails_then_later_items_are_not_visited()
    {
        var visited = new List<int>();

        var actual = items.Fold(0, (sum, item) =>
        {
            visited.Add(item);

            return item == 2 ? Result.Failure<int, string>("two") : Result.Success<int, string>(sum + item);
        });

        actual.ShouldBe(new Fail<int, string>("two"));
        visited.ShouldBe([1, 2]);
    }

    [Fact]
    public async Task when_fold_async_step_fails_then_later_steps_never_start()
    {
        var visited = new List<int>();

        var actual = await items.FoldAsync(0, (sum, item) =>
        {
            visited.Add(item);

            return Task.FromResult(item == 2 ? Result.Failure<int, string>("two") : Result.Success<int, string>(sum + item));
        });

        actual.ShouldBe(new Fail<int, string>("two"));
        visited.ShouldBe([1, 2]);
    }

    [Fact]
    public void when_from_nullable_reference_is_null_then_none() =>
        Option.FromNullable<string>(null).ShouldBe(Option.None<string>());

    [Fact]
    public void when_from_nullable_struct_has_value_then_some() =>
        Option.FromNullable((int?)5).ShouldBe(Option.Some(5));

    [Fact]
    public void when_get_value_or_default_on_none_then_fallback() =>
        Option.None<int>().GetValueOrDefault(9).ShouldBe(9);

    [Fact]
    public void when_get_value_or_default_on_some_then_value() =>
        Option.Some(3).GetValueOrDefault(9).ShouldBe(3);

    [Fact]
    public async Task when_try_run_async_with_token_operation_then_token_is_passed()
    {
        using var source = new CancellationTokenSource();

        var actual = await Try.RunAsync(token => Task.FromResult(token == source.Token), source.Token);

        actual.ShouldBe(new Success<bool>(true));
    }

    [Fact]
    public void when_reference_option_to_nullable_then_value_or_null()
    {
        Option.Some("a").ToNullable().ShouldBe("a");
        Option.None<string>().ToNullable().ShouldBeNull();
    }
}
