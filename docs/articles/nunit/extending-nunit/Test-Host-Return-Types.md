# Test Host Return Types

Added in **NUnit 5.1**

A test host builds tests with NUnit but may run some of them itself. The
[Unity Test Framework](https://docs.unity3d.com/Packages/com.unity.test-framework@latest/), for example, runs coroutine
tests that return `IEnumerator` on the game engine's main loop. NUnit marks a test, setup or teardown method
with such a return type as not runnable. With `TestHost.ReturnTypes`, the host tells NUnit which return types it runs
itself, and NUnit accepts these methods.

This extension point is for test hosts and runners, not for test code.

## How it works

1. Implement `IHostRunReturnTypes` (in `NUnit.Framework.Interfaces`). `RunsReturnType` returns `true` for the return
   types the host runs.
2. Set `TestHost.ReturnTypes` (in `NUnit.Framework.Internal`) before NUnit loads the tests. It is `null` by default.
3. When a test without an expected result, or a `SetUp`, `TearDown`, `OneTimeSetUp` or `OneTimeTearDown` method, has
   a return type NUnit would reject, NUnit asks the host. If the host runs that type, NUnit accepts the method. All
   other checks, such as arguments and `[Ignore]`, still apply.

[!code-csharp[HostRunReturnTypes](~/snippets/Snippets.NUnit/TestHostReturnTypesExamples.cs#HostRunReturnTypes)]

## Notes

1. NUnit doesn't run these methods any differently. The host must run them itself. If NUnit's own runner runs such a
   method, it calls the method and ignores the returned value. For an iterator method, the body then never runs and
   the test passes.
2. NUnit never asks the host about `void`, awaitable return types or tests with an expected result.
3. `RunsReturnType` is called while tests are built, possibly from several threads, so it should be fast and
   thread-safe.
4. There is one value per process, owned by the test host. To combine several hosts, register one implementation that
   asks each of them.
