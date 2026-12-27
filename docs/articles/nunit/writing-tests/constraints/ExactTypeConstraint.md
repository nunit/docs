---
uid: constraint-exacttype
---

# ExactType Constraint

`ExactTypeConstraint` tests that an object is exactly the specified type, not a derived type.

## Usage

```csharp
Is.TypeOf(Type expectedType)
Is.TypeOf<T>()
```

## Examples

[!code-csharp[ExactTypeConstraintExamples](~/snippets/Snippets.NUnit/Constraints/TypeConstraintSnippets.cs#ExactTypeConstraintExamples)]

## Union types

> [!NOTE]
> Union types need .NET 11 or later and C# 15.

From NUnit 5.1, `Is.TypeOf` tests the value a union type holds, not the union object, so `Is.TypeOf<Pet>()` fails
for a `Pet` union. A failure message shows the type of that value. See [InstanceOf Constraint](InstanceOfTypeConstraint.md#union-types) for the `Pet` union type the examples use.

[!code-csharp[UnionTypeConstraintExamples](~/snippets/Snippets.NUnit/Constraints/UnionTypeSnippets.cs#UnionTypeConstraintExamples)]

## Notes

1. `Is.TypeOf<T>()` checks that `actual.GetType() == typeof(T)`.
2. For inheritance-aware type checking (like C# `is`), use [InstanceOfTypeConstraint](InstanceOfTypeConstraint.md).
3. `null` values throw an exception since they have no type.

## See Also

* [InstanceOfType Constraint](InstanceOfTypeConstraint.md) - Inheritance-aware type checking
* [AssignableTo Constraint](AssignableToConstraint.md) - Type assignability check
