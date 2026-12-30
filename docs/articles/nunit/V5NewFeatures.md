---
uid: v5newfeatures
---

# NUnit 5 - New features

This page lists the enhancements in NUnit 5. For each one, it explains why it was needed and what it gives you.
For changes that may require you to update existing code, see
[NUnit 5 - A summary of the breaking changes](xref:v5breakingchanges). For the full list of changes, see the
[release notes](xref:frameworkreleasenotes).

The page covers NUnit 5.0 and the feature releases after it. An enhancement that came after 5.0 is marked with the
version that added it.

## New in NUnit 5.1

NUnit 5.1 is a feature release with cancellation as its main theme. It added:

* [Partitioning tests by fixture](#partitioning-tests-by-fixture)
* [C# 15 union types in constraints](#c-15-union-types-in-constraints)
* [Int128, UInt128 and Half in numeric assertions](#int128-uint128-and-half-in-numeric-assertions)
* [Categories, descriptions and properties on fixtures from a source](#categories-descriptions-and-properties-on-fixtures-from-a-source)
* [Stack traces that show only your own code](#stack-traces-that-show-only-your-own-code)
* [CancelAfter on setup and teardown methods](#cancelafter-on-setup-and-teardown-methods)
* [A cancellation token that follows the test run](#a-cancellation-token-that-follows-the-test-run)
* [Better NativeAOT support](#better-nativeaot-support)
* [Return types that a test host runs itself](#return-types-that-a-test-host-runs-itself)
* [The try count of the Retry attribute](#the-try-count-of-the-retry-attribute)

It also changed some behavior. See [Behavior changes in NUnit 5.1](#behavior-changes-in-nunit-51) before you upgrade.

## Test ordering and selection

### Test dependencies with `[DependsOnTest]` and `[DependsOnFixture]`

Issues [#51](https://github.com/nunit/nunit/issues/51) and [#5396](https://github.com/nunit/nunit/issues/5396)

* **Why:** Some tests have to run after others, for example database installation before upgrade tests. Until now,
  the only tool was `[Order]`, which sets a relative position but doesn't say which test depends on which, and doesn't
  react when the earlier test fails.
* **What's new:** `[DependsOnTest("TestName")]` makes a test run after another test in the same fixture, and
  `[DependsOnFixture(typeof(OtherFixture))]` makes a fixture run after another fixture. If the dependency fails, the
  dependent test isn't run, unless you set `AllowFailure = true`. NUnit reports circular dependencies as errors.
  If you run a single test from your IDE, NUnit also runs the tests it depends on, even though the filter excludes
  them.

```csharp
[Test]
public void Install() { ... }

[Test, DependsOnTest(nameof(Install))]
public void Upgrade() { ... }
```

> [!NOTE]
> `[Order]` is now marked `[Obsolete]`. Use `[DependsOnTest]` or `[DependsOnFixture]` instead. A test can't be part of
> both an `Order` chain and a dependency chain, and tests in a dependency chain can't run in parallel.

For more information, see [DependsOnTest](xref:attribute-dependsontest) and
[DependsOnFixture](xref:attribute-dependsonfixture).

### `TestContext.ActiveTests`

Issue [#5354](https://github.com/nunit/nunit/issues/5354)

* **Why:** A `[SetUpFixture]` often does expensive setup, such as starting a database or a browser, that only some
  tests need. There was no way to find out which tests would actually run after filtering, so the setup had to run
  every time.
* **What's new:** In a `[OneTimeSetUp]` or `[OneTimeTearDown]` method, `TestContext.CurrentContext.ActiveTests` lists
  the tests under the current suite that passed the filter. You can inspect them, for example their categories or
  attributes, and skip setup that no active test needs. The property works with every runner, and is `null` outside
  those methods.

For more information, see [TestContext](xref:testcontext).

### Partitioning tests by fixture

Added in **NUnit 5.1**. Issue [#5165](https://github.com/nunit/nunit/issues/5165)

* **Why:** A partition filter splits a large suite over several jobs, but it assigned each test case on its own. The
  tests of one fixture could end up in different jobs, so an expensive `[OneTimeSetUp]` ran in more than one job.
  Test names that differ from run to run, for example from random values, could also move a test to another
  partition.
* **What's new:** Add `:fixture` to the partition value to assign each fixture as a unit. All tests of a fixture then
  run in the same job. `:test` selects the default mode, which partitions individual test cases.

```shell
dotnet test -- NUnit.Where="partition == 2/5:fixture"
```

For more information, see [Partitioning Tests](xref:partitioningtests).

## Assertions and test data

### Type-safe `TestCaseData` expected results

Issue [#4717](https://github.com/nunit/nunit/issues/4717)

* **Why:** The generic `TestCaseData<T1, ...>` classes, added in NUnit 4.1, typed the arguments. However, `.Returns()`
  still took an `object`, so a wrongly typed expected result was only found at runtime. The fluent methods, such as
  `.SetName()`, also returned a plain `TestCaseData`, which lost the generic type.
* **What's new:** `.Returns()` on a generic `TestCaseData` returns a `TestCaseDataWithReturn<T1, ..., TReturn>`, so the
  compiler checks the expected result. `TestCaseData.Create(...)` infers the argument types. Fluent methods keep the
  generic type, and a generic instance can still be returned from a source declared as `IEnumerable<TestCaseData>`.

```csharp
private static IEnumerable<TestCaseDataWithReturn<int, int, int>> AddCases()
{
    yield return TestCaseData.Create(1, 2).Returns(3);
    yield return TestCaseData.Create(2, 3).SetName("Two plus three").Returns(5);
}
```

For more information, see [TestCaseData](xref:testcasedata).

### `ParamName` on argument exception constraints

Issue [#3947](https://github.com/nunit/nunit/issues/3947)

* **Why:** Checking which parameter caused an `ArgumentException` needed the long form
  `.With.Property("ParamName")`, which uses a string and isn't checked by the compiler.
* **What's new:** Generic exception constraints for `ArgumentException` and derived types have a `ParamName`
  property. It must come directly after the exception type in the constraint expression. It is a C# 14 extension
  property, so your test project needs C# 14 or later to use it.

```csharp
Assert.That(() => Parse(null!), Throws.ArgumentNullException.ParamName.EqualTo("input"));
Assert.That(() => Parse(""), Throws.InstanceOf<ArgumentException>().ParamName.EqualTo("input"));
```

For more information, see [Throws Constraint](xref:constraint-throws).

### Compile-time checks and awaitable async assertions

Issues [#5323](https://github.com/nunit/nunit/issues/5323) and [#4384](https://github.com/nunit/nunit/issues/4384)

* `Has.Attribute<T>()` now only accepts attribute types, so a wrong type is a compiler error instead of a failure at
  runtime.
* `Assert.ThrowsAsync`, `Assert.CatchAsync` and `Assert.DoesNotThrowAsync` are now truly asynchronous and must be
  awaited.

Both are breaking changes, and are described in
[NUnit 5 - A summary of the breaking changes](xref:v5breakingchanges).

### C# 15 union types in constraints

Added in **NUnit 5.1**. Issues [#5583](https://github.com/nunit/nunit/issues/5583),
[#5598](https://github.com/nunit/nunit/issues/5598) and [#5628](https://github.com/nunit/nunit/issues/5628)

* **Why:** A C# 15 union type wraps the value it holds. A constraint that looks at the union object instead of that
  value gives an answer you don't expect: a `Pet` union that holds a `Cat` isn't an instance of `Cat`, and a union
  that holds nothing isn't `null`.
* **What's new:** `Is.InstanceOf`, `Is.TypeOf` and `Is.AssignableTo` test the value a union holds, and failure
  messages show the type of that value. `Is.Null` and `Is.Default` pass only when the union holds no value.
  `Is.AssignableFrom` is true for each member type of the union. This works for `union` declarations and for custom
  union types marked with `[Union]`. Union types need .NET 11 or later and C# 15.

```csharp
public record Cat(string Name);
public record Dog(string Name);
public union Pet(Cat, Dog);

Pet pet = new Cat("Tom");
Assert.That(pet, Is.InstanceOf<Cat>());
Assert.That(pet, Is.Not.InstanceOf<Dog>());

Pet empty = default;
Assert.That(empty, Is.Null);
```

For more information, see [InstanceOf Constraint](xref:constraint-instanceoftype#union-types),
[ExactType Constraint](xref:constraint-exacttype#union-types),
[AssignableTo Constraint](xref:constraint-assignableto#union-types),
[AssignableFrom Constraint](xref:constraint-assignablefrom#union-types),
[Null Constraint](xref:constraint-null#union-types) and [Default Constraint](xref:constraint-default#union-types).

### `Int128`, `UInt128` and `Half` in numeric assertions

Added in **NUnit 5.1**. Issues [#5432](https://github.com/nunit/nunit/issues/5432),
[#5433](https://github.com/nunit/nunit/issues/5433), [#5340](https://github.com/nunit/nunit/issues/5340) and
[#5394](https://github.com/nunit/nunit/issues/5394)

* **Why:** NUnit compares numbers of different types by value, so `Is.EqualTo(42)` passes for a `long` of 42. The
  newer numeric types `Int128`, `UInt128` and `Half` were not part of this.
* **What's new:** These types are compared like the other numeric types: with each other, with the other numeric
  types, with a tolerance, and in the comparison constraints such as `Is.GreaterThan` and `Is.InRange`. Names of
  parameterized tests show their special values, such as the minimum and maximum, by name.

```csharp
Assert.That((Int128)42, Is.EqualTo(42));
Assert.That((Half)0.1, Is.EqualTo(0.1).Within(0.001));
Assert.That(Int128.MaxValue, Is.GreaterThan(long.MaxValue));
```

For more information, see [Equal Constraint](xref:constraint-equal).

### Categories, descriptions and properties on fixtures from a source

Added in **NUnit 5.1**. Issue [#3862](https://github.com/nunit/nunit/issues/3862)

* **Why:** `TestCaseData` can give each test case its own category, description and properties. `TestFixtureData`
  could not, so the fixtures from one `[TestFixtureSource]` could not be told apart in a filter.
* **What's new:** `TestFixtureData` has `SetCategory`, `SetDescription` and `SetProperty` methods. They apply to the
  fixture, and a filter on a fixture's category selects all the tests of that fixture.

```csharp
yield return new TestFixtureData("Chrome").SetCategory("Fast").SetProperty("Engine", "Blink");
yield return new TestFixtureData("Firefox").SetCategory("Slow").SetProperty("Engine", "Gecko");
```

For more information, see [TestFixtureData](xref:testfixturedata).

### Stack traces that show only your own code

Added in **NUnit 5.1**. Issue [#5043](https://github.com/nunit/nunit/issues/5043)

* **Why:** The stack trace of a failure still contained frames that say nothing about your test: NUnit's own
  methods, and the async state machine and awaiter frames between them. Only the assert frames at the top were
  removed.
* **What's new:** NUnit leaves out all its own frames and the .NET plumbing between them: reflection calls, async
  state machine and awaiter frames, and thread start-up. Frames of .NET methods that your code calls are kept. This
  applies to assertion failures, warnings and unexpected exceptions.

For more information, see [Assertions](xref:assertions).

## Timing and repetition

### Warning threshold for `[MaxTime]`

Issue [#5260](https://github.com/nunit/nunit/issues/5260)

* **Why:** `[MaxTime]` fails a test that takes too long, with nothing in between pass and fail. A test that is getting
  slower gave no signal until it crossed the limit.
* **What's new:** The optional `WarningTime` property sets a lower threshold. A passing test that takes longer than
  `WarningTime`, but less than the maximum, gets a *Warning* result. This makes performance drift visible before it
  becomes a failure.

```csharp
[Test, MaxTime(2000, WarningTime = 1000)]
public void ImportLargeFile() { ... }
```

For more information, see [MaxTime](xref:attribute-maxtime).

### Pass-percentage threshold for `[Repeat]`

Issue [#5220](https://github.com/nunit/nunit/issues/5220)

* **Why:** Some systems are not deterministic, for example an LLM-based chat bot. For these, "passes 9 times out of
  10" is a valid requirement, but `[Repeat]` required every run to pass.
* **What's new:** `RequiredPassPercentage` sets the percentage of runs that must pass (1-100, default 100). When it is
  below 100, all runs are executed and the result reports how many passed. Set `StopWhenOverallResultDetermined = true`
  to stop as soon as the outcome is certain, either because the threshold has already been reached or because it can
  no longer be reached.

```csharp
[Test, Repeat(20, RequiredPassPercentage = 90, StopWhenOverallResultDetermined = true)]
public void ChatBotAnswersCorrectly() { ... }
```

For more information, see [Repeat](xref:attribute-repeat).

### `CancelAfter` on setup and teardown methods

Added in **NUnit 5.1**. Issues [#5612](https://github.com/nunit/nunit/issues/5612) and
[#3513](https://github.com/nunit/nunit/issues/3513)

* **Why:** `[CancelAfter]` only limited test methods. A `[OneTimeSetUp]` that starts a database or a container is
  often the slowest step and the one most likely to hang, and it had no time limit. NUnit ignored the attribute on
  setup and teardown methods.
* **What's new:** `[CancelAfter]` works on `[SetUp]`, `[TearDown]`, `[OneTimeSetUp]` and `[OneTimeTearDown]`
  methods. The timeout applies to that method only, and the method gets its own token, as a `CancellationToken`
  parameter and as `TestContext.CurrentContext.CancellationToken`. `[CancelAfter]` on a fixture or a
  `[SetUpFixture]` now also covers its one-time methods. The `[OneTimeTearDown]` methods get a new token, so cleanup
  still runs after a setup method or a test was cancelled.

```csharp
[OneTimeSetUp, CancelAfter(5_000)]
public async Task StartDatabase(CancellationToken cancellationToken) { ... }

[SetUp, CancelAfter(1_000)]
public async Task ResetData(CancellationToken cancellationToken) { ... }
```

For more information, see [CancelAfter](xref:attribute-cancelafter#setup-and-teardown-methods).

### A cancellation token that follows the test run

Added in **NUnit 5.1**. Issue [#1821](https://github.com/nunit/nunit/issues/1821)

* **Why:** A test only got a cancellation token when it had `[CancelAfter]`. NUnit 5 doesn't abort threads, so when
  you stopped a run, for example from your IDE, every test that was already running went on to its end.
* **What's new:** Every test, setup and teardown method has a cancellation token, also without `[CancelAfter]`. It
  is available as `TestContext.CurrentContext.CancellationToken` or as a `CancellationToken` parameter, and it is
  cancelled when the test run is stopped. A test that passes the token on to the code under test stops at once. The
  `[CancelAfter]` tokens are linked to it, so stopping a run cancels them too.

```csharp
[Test]
public async Task ImportLargeFile(CancellationToken cancellationToken)
{
    await importer.ImportAsync(file, cancellationToken);
}
```

For more information, see [CancelAfter](xref:attribute-cancelafter#stopping-a-test-run),
[TestContext](xref:testcontext#cancellationtoken) and
[Time-Sensitive Tests](xref:time-sensitive-tests#stopping-a-test-run).

## Platform support

### .NET 10 target

Issue [#5316](https://github.com/nunit/nunit/issues/5316)

* **Why:** Projects targeting .NET 10 were using the .NET 8 build of NUnit, so they couldn't benefit from newer
  runtime APIs.
* **What's new:** NUnit now ships `net462`, `net8.0` and `net10.0` builds, and projects on .NET 10 or later get the
  `net10.0` build.

### Better NativeAOT support

Added in **NUnit 5.1**. Issues [#5554](https://github.com/nunit/nunit/issues/5554),
[#5646](https://github.com/nunit/nunit/issues/5646), [#5655](https://github.com/nunit/nunit/issues/5655) and
[#5658](https://github.com/nunit/nunit/issues/5658)

* **Why:** Under NativeAOT, parts of NUnit that rely on reflection failed. Async tests were reported as invalid,
  `Is.EqualTo` failed for `IEquatable<T>` types and threw for `ArraySegment<T>`, and the collection constraints threw
  "missing native code" for value types.
* **What's new:** Async tests, `Is.EqualTo` and the collection constraints now work under NativeAOT.

## Test hosts and runners

These enhancements are for test hosts and runners that build tests with NUnit but run some of them themselves, such
as the [Unity Test Framework](https://docs.unity3d.com/Packages/com.unity.test-framework@latest/). They don't change
how you write tests.

### Return types that a test host runs itself

Added in **NUnit 5.1**. Issue [#5564](https://github.com/nunit/nunit/issues/5564)

* **Why:** A host can run kinds of tests that NUnit doesn't know, for example coroutine tests that return
  `IEnumerator`. NUnit marked a test, setup or teardown method with such a return type as not runnable.
* **What's new:** The host implements `IHostRunReturnTypes` and assigns it to `TestHost.ReturnTypes` before NUnit
  loads the tests. NUnit then accepts methods with the return types the host says it runs. NUnit doesn't run these
  methods any differently, so the host must run them itself.

For more information, see [Test Host Return Types](extending-nunit/Test-Host-Return-Types.md).

### The try count of the `Retry` attribute

Added in **NUnit 5.1**. Issue [#5565](https://github.com/nunit/nunit/issues/5565)

* **Why:** A runner that retries tests itself needs the number of tries from `[Retry]`. The value was only stored in
  a private field, so the runner had to read it with reflection.
* **What's new:** `RetryAttribute` has a read-only `TryCount` property with the value passed to the constructor.

For more information, see [Retry](xref:attribute-retry).

## Behavior changes in NUnit 5.1

The release notes for NUnit 5.1 list no breaking changes, but these changes can affect existing tests, filters or
tools.

* **Full names of parameterized methods** ([#2363](https://github.com/nunit/nunit/issues/2363)): A parameterized
  method in a parameterized fixture becomes a suite that groups its test cases. The `FullName` of that suite now
  includes the fixture arguments, for example `MyNamespace.MyFixture("arg").MyMethod` instead of
  `MyNamespace.MyFixture.MyMethod`. A test filter on the old name matches nothing, and `dotnet test` doesn't fail
  when that happens. See [TestFixture](xref:attribute-testfixture#full-names-of-parameterized-methods).
* **`Is.Unique` on tuples** ([#5615](https://github.com/nunit/nunit/issues/5615)): Tuples, `KeyValuePair` and
  `DictionaryEntry` items are now compared part by part, the same way `Is.EqualTo` compares them. `IgnoreCase` applies
  to string and char parts, and parts that are collections are compared by content. Assertions that passed before
  can now fail. See [UniqueItems Constraint](xref:constraint-uniqueitems#tuples-keyvaluepair-and-dictionaryentry).
* **Test names from `SetArgDisplayNames(params object[])`** ([#5640](https://github.com/nunit/nunit/issues/5640)):
  This overload now formats values the same way as default test names, for example `""` instead of
  `<string.Empty>` and `1L` instead of `1`. Update test filters and result history that use the old names. See
  [TestCaseData](xref:testcasedata).
* **`SSCLI` and `Rotor` platform names removed** ([#5597](https://github.com/nunit/nunit/issues/5597)): The Shared
  Source CLI was last released in 2006. The constants `PlatformNames.SSCLI` and `PlatformNames.Rotor` and the enum
  value `RuntimeType.SSCLI` are removed, so code that uses them no longer compiles. `[Platform]` no longer accepts
  the names `"SSCLI"` and `"Rotor"`. Remove them from your `[Platform]` attributes.

## Under the hood

These changes don't affect how you write tests, but they make NUnit faster and easier to maintain.

* **Faster locking on .NET 10** ([#5387](https://github.com/nunit/nunit/issues/5387)): The work-item and parallel
  dispatcher code now uses the `System.Threading.Lock` type introduced in .NET 9, with a polyfill for older runtimes.
  Test projects on .NET 10 or later get the faster locking.
* **Argument validation throw helpers** ([#5348](https://github.com/nunit/nunit/issues/5348),
  [#5349](https://github.com/nunit/nunit/issues/5349)): Manual argument checks were replaced with the built-in
  `ArgumentNullException.ThrowIfNull` and `ArgumentOutOfRangeException.ThrowIf*` helpers, polyfilled for .NET
  Framework. The CA1510 and CA1512 analyzer rules are now enforced in the build.
* **Simpler overload resolution** ([#5267](https://github.com/nunit/nunit/issues/5267)): The
  `OverloadResolutionPriority` attributes added in 4.6 to handle the switch from `TestDelegate` to `Action` are
  removed. They are no longer needed now that the old delegate overloads are gone.
* **Fewer allocations when reporting progress** ([#5630](https://github.com/nunit/nunit/issues/5630), NUnit 5.1):
  `TestProgressReporter` now reuses one `XmlWriter` instead of creating a new one for every event. A run with many
  test cases allocates much less memory.
* **No filter for a single partition** ([#5452](https://github.com/nunit/nunit/issues/5452), NUnit 5.1): A partition
  filter with a count of 1, such as `1/1`, selects every test, so NUnit no longer creates a filter for it.
