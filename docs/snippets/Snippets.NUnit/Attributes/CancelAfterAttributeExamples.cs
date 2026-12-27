using NUnit.Framework;
#pragma warning disable NUnit1029  // Pending https://github.com/nunit/nunit.analyzers/issues/957

namespace Snippets.NUnit.Attributes
{
    public class CancelAfterAttributeExamples
    {
        #region TestWithCancellationToken
        [Test, CancelAfter(2_000)]
        public void RunningTestUntilCanceled(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                /* */
            }
        }
        #endregion

        #region TestCaseSourceWithCancellationToken
        private static int[] _simpleValues = [2, 4, 6, 8];

        [TestCaseSource(nameof(_simpleValues)), CancelAfter(1_000)]
        public void TestCaseSourceWithCancellationToken(int a, CancellationToken cancellationToken)
        {
            Assert.That(cancellationToken, Is.Not.Default);

            while (!cancellationToken.IsCancellationRequested)
            {
                /* */
            }
        }
        #endregion

        #region TestCaseWithCancellationToken
        [CancelAfter(2000)]
        [TestCase("http://example.com/1")]
        [TestCase("http://example.com/2")]
        public async Task PotentiallyLongRunningTest(string uri, CancellationToken token)
        {
            await Task.Delay(10, token);
            Assert.That(uri, Does.StartWith("http://"));
        }
        #endregion
    }

    #region CancelAfterOnSetUpAndTearDownMethods
    public class DatabaseTests
    {
        // The limit applies to this method only; the method gets its own token
        [OneTimeSetUp, CancelAfter(5_000)]
        public async Task StartDatabase(CancellationToken cancellationToken)
        {
            await Task.Delay(10, cancellationToken); // Start the database
        }

        [SetUp, CancelAfter(1_000)]
        public async Task ResetData(CancellationToken cancellationToken)
        {
            await Task.Delay(10, cancellationToken); // Reset the test data
        }

        [Test]
        public void QueryReturnsRows()
        {
            Assert.Pass();
        }
    }
    #endregion

    #region CancelAfterOnFixtureCoversOneTimeMethods
    // The limit applies to each test, to all OneTimeSetUp methods together
    // and to all OneTimeTearDown methods together
    [TestFixture, CancelAfter(2_000)]
    public class ServiceTests
    {
        [OneTimeSetUp]
        public async Task StartService()
        {
            await Task.Delay(10, TestContext.CurrentContext.CancellationToken);
        }

        [Test]
        public async Task ServiceResponds(CancellationToken cancellationToken)
        {
            await Task.Delay(10, cancellationToken);
            Assert.Pass();
        }

        [OneTimeTearDown]
        public async Task StopService()
        {
            // A new token, so cleanup can still run after a cancelled OneTimeSetUp or test
            await Task.Delay(10, TestContext.CurrentContext.CancellationToken);
        }
    }
    #endregion

#pragma warning disable NUnit1027 // The analyzer does not know the run-wide token of NUnit 5.1 yet
    #region CancellationTokenWithoutCancelAfter
    public class StopRunTests
    {
        // No CancelAfter: the token is cancelled only when the test run is stopped
        [Test]
        public async Task LongRunningTest(CancellationToken cancellationToken)
        {
            await Task.Delay(10, cancellationToken);
            Assert.That(TestContext.CurrentContext.CancellationToken.IsCancellationRequested, Is.False);
        }
    }
    #endregion
}
