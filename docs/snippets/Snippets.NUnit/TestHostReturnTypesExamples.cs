using System.Collections;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;

namespace Snippets.NUnit;

public class TestHostReturnTypesExamples
{
    #pragma warning disable NUnit1007 // The method has non-void return type, but no result is expected in ExpectedResult
    #region HostRunReturnTypes
    // A host that runs IEnumerator methods as coroutines on its own main loop
    public sealed class CoroutineReturnTypes : IHostRunReturnTypes
    {
        // Called while tests are built, possibly from several threads: keep it fast and thread-safe
        public bool RunsReturnType(Type returnType) => typeof(IEnumerator).IsAssignableFrom(returnType);
    }

    public static class CoroutineHost
    {
        // Call this before NUnit loads the tests
        public static void Register() => TestHost.ReturnTypes = new CoroutineReturnTypes();
    }

    // With the host registered, NUnit accepts these methods instead of marking them not runnable.
    // The host must run them itself: NUnit's own runner would call them and ignore the returned value.
    // Note that the NUnit.Analyzer diagnostic NUnit1007 will as default warn against a test returning a value
    // when the test hasn't been configured with `ExpectedResult` - the diagnostic can be configured to
    // permit this via `dotnet_diagnostic.NUnit1007.accepted_return_types`.
    public abstract class PlayerTests // abstract only so that this documentation project doesn't load it
    {
        [SetUp]
        public IEnumerator LoadScene()
        {
            yield return null;
        }

        [Test]
        public IEnumerator PlayerMoves()
        {
            yield return null;
        }
    }
    #endregion
    #pragma warning restore NUnit1007 // The method has non-void return type, but no result is expected in ExpectedResult
}
