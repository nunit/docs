---
uid: assertions
---

# Assertions

Assertions are central to unit testing in any of the xUnit frameworks, and NUnit is no exception. NUnit provides a rich
set of assertions as static methods of the Assert class.

If an assertion fails, the method call does not return and an error is reported. If a test contains multiple assertions,
any that follow the one that failed will not be executed. For this reason, it's usually best to try for one assertion
per test.

Each method may be called without a message, with a simple text message or with a message with interpolated arguments
(aka interpolated string).

## Two Models

In NUnit 3.0 and higher, assertions are written primarily using the `Assert.That` method, which takes [constraint
objects](xref:constraints) as an argument. We call this the [Constraint Model](xref:constraintmodel) of assertions.

In earlier versions of NUnit, a separate method of the Assert class was used for each different assertion. This [Classic
Model](xref:classicmodel) is still supported but since no new features have been added to it for some time, the
constraint-based model must be used in order to have full access to NUnit's capabilities.

For example, the following code must use the constraint model. There is no real classic equivalent.

[!code-csharp[ConstraintWithoutClassicEquivalent](~/snippets/Snippets.NUnit/ClassicVsConstraintAssertions.cs#ConstraintWithoutClassicEquivalent)]

Where equivalents do exist, the two approaches will always give the same result, because the methods of the classic
approach have all been implemented internally using constraints. For example...

[!code-csharp[ClassicAndConstraintsAreEquivalent](~/snippets/Snippets.NUnit/ClassicVsConstraintAssertions.cs#ClassicAndConstraintsAreEquivalent)]

### Some notes on the Classic/Legacy asserts

**From version 5**
`StringAssert`, `CollectionAssert`, `FileAssert` and `DirectoryAssert` are back in the `NUnit.Framework` namespace.
You no longer need `using NUnit.Framework.Legacy;` for these. `ClassicAssert` remains in `NUnit.Framework.Legacy`.

**From version 4.5**
The Classic assertions are back in the `NUnit.Framework` namespace.  
You don't need to add what is described below for these.

PS: There are a few that are still there, we'll get them over in
the next releases.

[!NOTE]
The Classic assertions are still available in the `NUnit.Framework.Legacy` too,
so you don't need to refactor back. You now have both worlds at the same time.

**Versions 4.0 to 4.4**
The classic/legacy asserts, like `ClassicAssert.AreEqual`, have now been moved into its own project (namespace), and
may later be released as a separate package.  They are now in the namespace `NUnit.Framework.Legacy`, and the `Assert`
have been renamed to `ClassicAssert`.

If you're upgrading from NUnit 3.X to NUnit 4, you need to add a using for `NUnit.Framework.Legacy` to your test
classes, and rename all classic asserts from `Assert` to `ClassicAssert`.

You *can* freely mix the constraint model assertions and the classic asserts in the same test class.

All assertions in the `ClassicAssert` class are rerouting to use the constraint model.

As shown in the example in [Towards NUnit 4](xref:towardsnunit4), error message have been enhanced so that you see the
Assert expression.  This also works for the ClassicAsserts, but what you will see there is the equivalent constraint
expression.

![Classic-Assert-Fails](../../../../images/nunit-classic-asserts-fails.png)

## What appears in a failure message

A failed assertion reports the constraint's message and the stack trace of the assertion.

From NUnit 5.1, the stack trace shows only your own code. Earlier versions removed only the assert frames at the top
and cut the trace at the reflection call. Now NUnit leaves out all its own frames and the .NET plumbing between them:
reflection calls, the async state machine and awaiter frames, and thread start-up. Frames of .NET methods that your
code calls are kept. On .NET Framework, an async method shows as `Fixture.Method()` instead of its state machine
`Fixture.<Method>d__8.MoveNext()`. This applies to assertion failures, warnings and unexpected exceptions.

If a test fails with an unexpected exception, NUnit reports the exception's type and message, the entries in its
`Exception.Data`, its public properties, and the same for every inner exception. This is a handy way to attach context,
such as the row being processed, without writing any logging code:

[!code-csharp[ExceptionDataOuterAndInner](~/snippets/Snippets.NUnit/ExceptionDataExamples.cs#ExceptionDataOuterAndInner)]

```text
System.InvalidOperationException : Import failed
Data:
  Row: 42
  ----> System.FormatException : Invalid number
Data:
  Column: Amount
```

Starting with NUnit 4.6.0, the public properties of an exception are shown as well, except those inherited from
`System.Exception`, such as `Message` and `StackTrace`. A custom exception type can carry its details as ordinary
properties:

[!code-csharp[ExceptionDataCustomException](~/snippets/Snippets.NUnit/ExceptionDataExamples.cs#ExceptionDataCustomException)]

```text
Snippets.NUnit.ExceptionDataExamples+ImportException : Import failed
  Row: 42
  Column: Amount
```

If a property getter throws, NUnit shows `<getter threw ExceptionType(message)>` for that property instead of failing
to report the original exception. In versions before 4.6.0, only `Exception.Data` is shown, so a custom exception has to
put its details in `Data` to have them reported.

The message ends up in the `<message>` element of the [test result XML](xref:testresultxmlformat).
