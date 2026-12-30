---
uid: constraint-assignablefrom
---

# AssignableFrom Constraint

`AssignableFromConstraint` tests that an instance of the specified type can be assigned to the actual value's type. In
other words, the actual value's type is a base type or interface of the expected type.

## Usage

```csharp
Is.AssignableFrom(Type expectedType)
Is.AssignableFrom<T>()
```

## Examples

[!code-csharp[AssignableFromConstraintExamples](~/snippets/Snippets.NUnit/Constraints/TypeConstraintSnippets.cs#AssignableFromConstraintExamples)]

## Union types

> [!NOTE]
> Union types need .NET 11 or later and C# 15.

From NUnit 5.1, `Is.AssignableFrom` is true for a union type and each of its member types, because the union can be
created from a value of a member type. Unlike the other type constraints, it tests the union type itself, not the
value it holds. See [InstanceOf Constraint](InstanceOfTypeConstraint.md#union-types) for the `Pet` union type the examples use.

[!code-csharp[UnionTypeConstraintExamples](~/snippets/Snippets.NUnit/Constraints/UnionTypeSnippets.cs#UnionTypeConstraintExamples)]

## Notes

1. `Is.AssignableFrom<T>()` is true when `actualType.IsAssignableFrom(typeof(T))`.
2. This tests "can I assign an instance of T to this variable?".
3. This is the reverse of [AssignableToConstraint](AssignableToConstraint.md).

## See Also

* [AssignableTo Constraint](AssignableToConstraint.md) - Reverse direction check
* [InstanceOfType Constraint](InstanceOfTypeConstraint.md) - Test if object is instance of type
* [ExactType Constraint](ExactTypeConstraint.md) - Test for exact type match
