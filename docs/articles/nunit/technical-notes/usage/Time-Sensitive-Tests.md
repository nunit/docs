---
uid: time-sensitive-tests
---

# Time-Sensitive Tests

A test that depends on how long something takes can fail on a busy machine even when the code under test works. This
page describes what NUnit's own CI showed, how to write such tests so they hold up, and why cleaning up in `TearDown`
matters when a test starts work that keeps running.

## What A Busy Machine Does To Timing

NUnit's own test `StopRun_WhenTestIsRunning_StopsTest` starts a run, stops it, and waited 1.5 or 2 seconds for the run to
complete. Normally the run completes about 2 ms after the stop for tests that observe the cancellation token, and about
490 ms after the stop for tests that don't. On the GitHub Windows CI runners (4 virtual CPUs, five test processes in
parallel), the run now and then took more than 1.5 seconds, also for work that normally takes 2 ms. This happened on every
target framework, from .NET Framework 4.6.2 to .NET 11. On a 28-core developer machine, about 1,000 runs under full CPU
load never failed. See [issue 5648](https://github.com/nunit/nunit/issues/5648) for the details.

So a short, fixed time limit in a test is a guess about the machine it runs on. On a developer machine the guess holds;
on a small or busy CI agent it fails now and then, with no bug in the code.

## Writing Time-Sensitive Tests

1. Give time limits generous margins: seconds, not hundreds of milliseconds. A limit only has to catch a hang, not
   measure speed.
2. Assert on the outcome, not on the duration. NUnit's test now waits up to 30 seconds for the stop to complete
   ([PR 5649](https://github.com/nunit/nunit/pull/5649)), and shows that the stop worked by what ran: not all selected
   tests started or passed, and a test that observes the cancellation token was cancelled.
3. The same applies to [`CancelAfter`](xref:attribute-cancelafter), [`Timeout`](xref:attribute-timeout),
   [`MaxTime`](xref:attribute-maxtime) and [`After`](xref:constraint-delayed): set the limit well above the time the code
   normally needs.
4. A time limit can still guard against an algorithmic regression. NUnit's `LargeStringCollection` tests use
   [`MaxTime`](xref:attribute-maxtime) to catch a return of the slow `CollectionAssert.AreEquivalent` from
   [issue 2799](https://github.com/nunit/nunit/issues/2799). They run in 2 to 8 ms, warn at 50 ms and fail at
   1000 ms. The limit catches a change in complexity, not normal variation. Measure smaller performance changes in a
   benchmark, not in a unit test that runs on shared CI agents.

The examples below use a `BackgroundCounter`, a small class that counts in a background `Task` until it is stopped.

### Poll For The Outcome

Don't sleep for a fixed time and then check. Poll with [`After`](xref:constraint-delayed) instead: the test goes on as
soon as the condition holds, so a generous limit costs nothing when the machine is fast.

[!code-csharp[PollForOutcome](~/snippets/Snippets.NUnit/TimeSensitiveTestsExamples.cs#PollForOutcome)]

### Give CancelAfter A Generous Limit

[!code-csharp[GenerousCancelAfter](~/snippets/Snippets.NUnit/TimeSensitiveTestsExamples.cs#GenerousCancelAfter)]

### Guard Against A Regression

[!code-csharp[RegressionGuard](~/snippets/Snippets.NUnit/TimeSensitiveTestsExamples.cs#RegressionGuard)]

## Clean Up Running Work In TearDown

When a test starts work that keeps running on its own, such as a test run, a timer, a thread, a `Task` or an event
subscription, the test must stop that work and wait for it in [`TearDown`](xref:attribute-teardown). `TearDown` runs
when the test method ends, also when the test fails. That includes a test that
[`CancelAfter`](xref:attribute-cancelafter) or a stop of the run cancels, once the test observes the token. Stopping a
run never aborts threads; see [Stopping A Test Run](#stopping-a-test-run).

`TearDown` is not guaranteed to run:

* A test that ignores the token, or hangs, doesn't end, so its `TearDown` doesn't run.
* On .NET Framework, [`Timeout`](xref:attribute-timeout) aborts the test thread, and `TearDown` normally runs after
  that. But the time limit also covers `SetUp` and `TearDown`, so the abort can cut `TearDown` itself short. And the
  runtime can't abort a thread while it runs native code, so a test that hangs there doesn't end.
* A killed process runs no `TearDown`.

When `CancelAfter` or a stop of the run has cancelled the test, `TearDown` gets the same token, already cancelled. This
holds also when `TearDown` has its own `CancelAfter`. So don't pass that token to the code that stops the work and
waits for it: the wait ends at once. Give the wait its own timeout instead:

[!code-csharp[CleanUpInTearDown](~/snippets/Snippets.NUnit/TimeSensitiveTestsExamples.cs#CleanUpInTearDown)]

Without such a `TearDown`, a single slow or failing test turns into two failures. In NUnit's test, the fixture itself is the listener
for the run's events, and `SetUp` resets the event counters before each test. When a run stalled, the test failed on its
time limit and ended, but the run went on. Its late events arrived while the next test case was running and were counted
there, so that test case failed too, with a misleading message:

```text
Not all suites terminated after cooperative stop
  Expected: 4
  But was:  6
```

The second failure has nothing to do with the second test case, so it sends the reader in the wrong direction. The fix
is a `TearDown` that stops a run that is still going and waits for it to complete. It also waits when the run's
top-level item is already complete, because the run can still be sending its last events at that point:

```csharp
[TearDown]
public void StopUnfinishedRun()
{
    // A run that is still going sends its events to this fixture,
    // which would count them in the next test.
    if (_runner.IsTestRunning || _runner.IsTestComplete)
    {
        _runner.StopRun();
        _runner.WaitForCompletion(StopRunCompletionTimeout);
    }
}
```

The same pattern applies to any fixture that keeps state which background work can still change after the test ends.

## Stopping A Test Run

`ITestAssemblyRunner.StopRun` asks the run to stop; it does not wait for it. Tests that observe the cancellation token
end quickly, and tests that don't, run to their end. Either way, on a busy machine it can take seconds before the run
completes. Code that stops a run, such as a runner or a test that drives `ITestAssemblyRunner`, should wait for
completion with a generous timeout. NUnit can't force a stop: a test that doesn't observe the cancellation token runs
until it ends or the process is killed. Since version 6.4, the NUnit 3 Test Adapter waits up to 5 seconds for the run to
end after a stop.

## Running Target Frameworks In CI

`dotnet test` runs the target frameworks of a multi-targeted test project in parallel. On a small CI agent this adds to
the load. To run them one after another:

```shell
dotnet test -p:TestTfmsInParallel=false
```

## See Also

* [TearDown Attribute](xref:attribute-teardown)
* [SetUp and TearDown](SetUp-and-TearDown.md)
* [CancelAfter Attribute](xref:attribute-cancelafter)
* [Timeout Attribute](xref:attribute-timeout)
* [MaxTime Attribute](xref:attribute-maxtime)
* [Delayed Constraint](xref:constraint-delayed)
