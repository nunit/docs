using NUnit.Framework;

namespace Snippets.NUnit;

public class TimeSensitiveTestsExamples
{
    /// <summary>
    /// Counts in the background until it is stopped.
    /// </summary>
    public sealed class BackgroundCounter
    {
        private readonly CancellationTokenSource _stop = new();
        private Task _loop = Task.CompletedTask;
        private int _count;

        public int Count => Volatile.Read(ref _count);

        public void Start() => _loop = Task.Run(Loop);

        public bool Stop(TimeSpan timeout)
        {
            _stop.Cancel();
            return _loop.Wait(timeout);
        }

        private async Task Loop()
        {
            try
            {
                while (true)
                {
                    Interlocked.Increment(ref _count);
                    await Task.Delay(10, _stop.Token);
                }
            }
            catch (OperationCanceledException)
            {
            }
        }
    }

    #region PollForOutcome
    public class PollForOutcome
    {
        [Test]
        public void Counter_Counts()
        {
            var counter = new BackgroundCounter();
            counter.Start();

            // Fragile: Thread.Sleep(50) and then Assert.That(counter.Count, Is.GreaterThan(0)).
            // Instead, poll for the outcome, with a limit that only has to catch a hang.
            Assert.That(() => counter.Count, Is.GreaterThan(0).After(10).Seconds.PollEvery(10).MilliSeconds);

            Assert.That(counter.Stop(TimeSpan.FromSeconds(30)), Is.True);
        }
    }
    #endregion

    #region GenerousCancelAfter
    public class GenerousCancelAfter
    {
        [Test]
        [CancelAfter(30_000)]
        public async Task Import_ReadsAllRecords(CancellationToken cancellationToken)
        {
            // The import normally takes about 100 ms. CancelAfter(200) would fail now and then on a busy
            // CI agent. 30 seconds still catches a hang.
            var records = await ImportAsync(cancellationToken);

            // Assert on the outcome, not on how long it took.
            Assert.That(records, Has.Count.EqualTo(3));
        }

        private static async Task<List<string>> ImportAsync(CancellationToken cancellationToken)
        {
            await Task.Delay(100, cancellationToken);
            return ["a", "b", "c"];
        }
    }
    #endregion

    #region RegressionGuard
    public class RegressionGuard
    {
        [Test]
        [MaxTime(1000, WarningTime = 50)]
        public void Sort_LargeList_IsNotQuadratic()
        {
            // Normally 1 to 5 ms. The warning shows a slowdown, the failure catches a change in complexity.
            var list = Enumerable.Range(0, 10_000).Reverse().ToList();

            list.Sort();

            Assert.That(list, Is.Ordered);
        }
    }
    #endregion

    #region CleanUpInTearDown
    public class CleanUpInTearDown
    {
        private static readonly TimeSpan StopTimeout = TimeSpan.FromSeconds(30);
        private BackgroundCounter _counter = null!;

        [SetUp]
        public void StartCounter()
        {
            _counter = new BackgroundCounter();
            _counter.Start();
        }

        [TearDown]
        public void StopCounter()
        {
            // Runs also when the test fails, so the counter never outlives the test.
            // Use a timeout of its own, not the test's CancellationToken: after CancelAfter that token
            // is already cancelled, and the wait would end at once.
            Assert.That(_counter.Stop(StopTimeout), Is.True, "Counter did not stop");
        }

        [Test]
        public void Counter_Counts()
        {
            Assert.That(() => _counter.Count, Is.GreaterThan(0).After(10).Seconds.PollEvery(10).MilliSeconds);
        }
    }
    #endregion
}
