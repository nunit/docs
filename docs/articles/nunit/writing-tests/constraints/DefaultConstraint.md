---
uid: constraint-default
---

# DefaultConstraint

`DefaultConstraint` tests that the actual value is the default value for the type.

It is implemented equal to the C# keyword `default`.

## Constructor

```csharp
DefaultConstraint()
```

## Syntax

```csharp
Is.Default
Has.Length.Default
Has.Count.Default
Is.Not.Default
```

All resolvable properties of `Has` can be used with the `Default` property.
`Default` can be used with the `Not` operator.
`Default` can be used with the combinatorial operators.

## Examples of use

[!code-csharp[DefaultConstraintExample](~/snippets/Snippets.NUnit/DefaultConstraintExamples.cs#DefaultConstraintExample)]

## Union types

> [!NOTE]
> Union types need .NET 11 or later and C# 15.

From NUnit 5.1, a union type that holds no value is `Is.Default`, and a union that holds a value is not, whatever
that value is. See [InstanceOf Constraint](InstanceOfTypeConstraint.md#union-types) for the `Pet` union type the examples use.

[!code-csharp[UnionNullDefaultExamples](~/snippets/Snippets.NUnit/Constraints/UnionTypeSnippets.cs#UnionNullDefaultExamples)]

## Version

From version 4.0.0
