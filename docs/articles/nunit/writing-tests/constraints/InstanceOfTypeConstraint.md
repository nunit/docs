---
uid: constraint-instanceoftype
---

# InstanceOfType Constraint

`InstanceOfTypeConstraint` tests that an object is an instance of the specified type or any derived type. This is
equivalent to the C# `is` operator.

## Usage

```csharp
Is.InstanceOf(Type expectedType)
Is.InstanceOf<T>()
```

## Examples

[!code-csharp[InstanceOfTypeConstraintExamples](~/snippets/Snippets.NUnit/Constraints/TypeConstraintSnippets.cs#InstanceOfTypeConstraintExamples)]

## Union types

> [!NOTE]
> Union types need .NET 11 or later and C# 15.

From NUnit 5.1, `Is.InstanceOf` tests the value a union type holds, not the union object. A failure message shows
the type of that value.

A union type is a C# 15 `union` declaration:

[!code-csharp[UnionTypeDeclaration](~/snippets/Snippets.NUnit/Constraints/UnionTypeSnippets.cs#UnionTypeDeclaration)]

NUnit also supports a custom union type: a type with the `[Union]` attribute, a public `object Value` property and a
public constructor with one parameter for each member type.

[!code-csharp[CustomUnionTypeDeclaration](~/snippets/Snippets.NUnit/Constraints/UnionTypeSnippets.cs#CustomUnionTypeDeclaration)]

[!code-csharp[UnionTypeConstraintExamples](~/snippets/Snippets.NUnit/Constraints/UnionTypeSnippets.cs#UnionTypeConstraintExamples)]

## Notes

1. `Is.InstanceOf<T>()` is equivalent to C#'s `value is T` expression.
2. For exact type matching (no inheritance), use [ExactTypeConstraint](ExactTypeConstraint.md).
3. `null` always fails `Is.InstanceOf` for any type.

## See Also

* [ExactType Constraint](ExactTypeConstraint.md) - Exact type match, no inheritance
* [AssignableTo Constraint](AssignableToConstraint.md) - Type assignability check
* [AssignableFrom Constraint](AssignableFromConstraint.md) - Reverse assignability check
