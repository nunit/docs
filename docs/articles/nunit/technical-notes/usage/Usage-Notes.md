# Usage Notes

Notes on how NUnit behaves in specific areas, beyond what the attribute and assertion pages cover.

## Writing Tests

* [SetUp and TearDown](SetUp-and-TearDown.md) - In which order NUnit calls setup and teardown methods, also with
  inheritance.
* [Parameterized Tests](Parameterized-Tests.md) - How NUnit creates the arguments for parameterized tests, and when.
* [Time-Sensitive Tests](Time-Sensitive-Tests.md) - Time limits that hold up on busy CI machines, and stopping work
  that is still running when a test ends.

## Running Tests

* [Framework Parallel Test Execution](Framework-Parallel-Test-Execution.md) - Running tests in parallel within one test
  assembly.
* [Engine Parallel Test Execution](Engine-Parallel-Test-Execution.md) - Running test assemblies in parallel, each in its
  own process.
* [Runtime Selection](Runtime-Selection.md) - Which .NET runtime the engine runs a test assembly under.
* [Platform Selection](Platform-Selection.md) - When tests run in a 32-bit or 64-bit process.
* [Assembly Isolation](Assembly-Isolation.md) - How the engine isolates test assemblies in processes and AppDomains.
* [Configuration Files](Configuration-Files.md) - Which `.config` file a test assembly uses.
* [Debugging Support](Debugging-Support.md) - Framework settings for debugging tests, such as breaking at each failed
  assertion inside `Assert.Multiple`.
* [Trace and Debug Output](Trace-and-Debug-Output.md) - How to see `Trace` and `Debug` output from tests.
* [Counting Tests](Counting-Tests.md) - How the framework counts test cases, and which results count as passed, failed,
  inconclusive or skipped.

## Files And Formats

* [XML Formats](XML-Formats.md) - Overview of the XML that NUnit uses.
* [Test Result XML Format](Test-Result-XML-Format.md) - The test result file.
* [Test Filters](Test-Filters.md) - The XML for test filters passed to the framework.
* [NUnit Project XML Format](NUnit-Project-XML-Format.md) - The `.nunit` project file.
* [NUnit Test Projects](xref:nunittestprojects) - Running several test assemblies together with a `.nunit` project
  file.
