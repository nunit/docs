# NUnit1039

## OneTimeSetUp and OneTimeTearDown methods must be static with InstancePerTestCase

| Topic    | Value                                                                                                                                                                                             |
| :------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Id       | NUnit1039                                                                                                                                                                                         |
| Severity | Error                                                                                                                                                                                             |
| Enabled  | True                                                                                                                                                                                              |
| Category | Structure                                                                                                                                                                                         |
| Code     | [OneTimeSetUpTearDownMustBeStaticAnalyzer](https://github.com/nunit/nunit.analyzers/blob/4.16.0/src/nunit.analyzers/OneTimeSetUpTearDownMustBeStatic/OneTimeSetUpTearDownMustBeStaticAnalyzer.cs) |

## Description

OneTimeSetUp and OneTimeTearDown methods must be static when the fixture lifecycle is InstancePerTestCase.

The lifecycle can be specified on an individual fixture or at the assembly level.

## How to fix violations

Make the one-time setup or teardown method static:

```csharp
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public class TestFixture
{
    [OneTimeSetUp]
    public static void SetUp() { }
}
```

<!-- start generated config severity -->
## Configure severity

### Via ruleset file

Configure the severity per project, for more info see
[MSDN](https://learn.microsoft.com/en-us/visualstudio/code-quality/using-rule-sets-to-group-code-analysis-rules?view=vs-2022).

### Via .editorconfig file

```ini
# NUnit1039: OneTimeSetUp and OneTimeTearDown methods must be static with InstancePerTestCase
dotnet_diagnostic.NUnit1039.severity = chosenSeverity
```

where `chosenSeverity` can be one of `none`, `silent`, `suggestion`, `warning`, or `error`.

### Via #pragma directive

```csharp
#pragma warning disable NUnit1039 // OneTimeSetUp and OneTimeTearDown methods must be static with InstancePerTestCase
Code violating the rule here
#pragma warning restore NUnit1039 // OneTimeSetUp and OneTimeTearDown methods must be static with InstancePerTestCase
```

Or put this at the top of the file to disable all instances.

```csharp
#pragma warning disable NUnit1039 // OneTimeSetUp and OneTimeTearDown methods must be static with InstancePerTestCase
```

### Via attribute `[SuppressMessage]`

```csharp
[System.Diagnostics.CodeAnalysis.SuppressMessage("Structure",
    "NUnit1039:OneTimeSetUp and OneTimeTearDown methods must be static with InstancePerTestCase",
    Justification = "Reason...")]
```
<!-- end generated config severity -->
