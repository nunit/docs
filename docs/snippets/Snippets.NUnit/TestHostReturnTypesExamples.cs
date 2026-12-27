using System.Collections;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;

#pragma warning disable NUnit1007 // The analyzer does not know about return types a test host runs

namespace Snippets.NUnit;

public class TestHostReturnTypesExamples
{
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
}
