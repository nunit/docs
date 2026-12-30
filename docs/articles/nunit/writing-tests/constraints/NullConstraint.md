---
uid: constraint-null
---

# Null Constraint

`NullConstraint` tests that a value is `null`. This is one of the most commonly used constraints for verifying that
references have not been assigned or have been explicitly set to `null`.

## Usage

```csharp
Is.Null
Is.Not.Null
```

## Examples

[!code-csharp[NullConstraintExamples](~/snippets/Snippets.NUnit/Constraints/ComparisonConstraintSnippets.cs#NullConstraintExamples)]

## Union types

> [!NOTE]
> Union types need .NET 11 or later and C# 15.

From NUnit 5.1, a union type that holds no value is null for `Is.Null`, even though the union itself is not.
See [InstanceOf Constraint](InstanceOfTypeConstraint.md#union-types) for the `Pet` union type the examples use.

[!code-csharp[UnionNullDefaultExamples](~/snippets/Snippets.NUnit/Constraints/UnionTypeSnippets.cs#UnionNullDefaultExamples)]

## Notes

1. For value types, consider using `Is.Default` instead, which tests for the default value of the type.
2. When testing nullable value types (`int?`, `bool?`, etc.), `Is.Null` works as expected.

## See Also

* [Default Constraint](DefaultConstraint.md)
