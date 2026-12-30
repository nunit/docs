---
uid: constraint-uniqueitems
---

# UniqueItems Constraint

`UniqueItemsConstraint` tests that an `IEnumerable` contains no duplicate items.

## Usage

```csharp
Is.Unique
```

## Modifiers

```csharp
.IgnoreCase
.IgnoreWhiteSpace              // NUnit 4.2+
.Using(IComparer comparer)
.Using(IEqualityComparer comparer)
.Using<T>(IComparer<T> comparer)
.Using<T>(IEqualityComparer<T> comparer)
.Using<T>(Comparison<T> comparer)
.Using<T>(Func<T, T, bool> comparer)
.UsingPropertiesComparer()     // NUnit 4.1+
```

## Examples

[!code-csharp[UniqueItemsConstraintExamples](~/snippets/Snippets.NUnit/Constraints/CollectionConstraintSnippets.cs#UniqueItemsConstraintExamples)]

### Tuples, KeyValuePair and DictionaryEntry

From NUnit 5.1, tuples, `KeyValuePair` and `DictionaryEntry` items are compared part by part with NUnit's equality
rules, the same way `Is.EqualTo` compares them. `IgnoreCase` applies to string and char parts, `IgnoreWhiteSpace` and
`IgnoreLineEndingFormat` to string parts, and parts that are collections are compared by content.

[!code-csharp[UniqueItemsConstraintTupleExamples](~/snippets/Snippets.NUnit/Constraints/CollectionConstraintSnippets.cs#UniqueItemsConstraintTupleExamples)]

> [!IMPORTANT]
> Assertions that passed before NUnit 5.1 can now fail. If such an assertion fails after upgrading, the collection
> really does contain items that NUnit considers equal.

## Notes

1. An empty collection is considered unique (no duplicates possible).
2. Duplicates are determined using the default equality comparer unless a custom comparer is specified.

## See Also

* [CollectionEquivalent Constraint](CollectionEquivalentConstraint.md) - Test collection equivalence
* [AllItems Constraint](AllItemsConstraint.md) - Test all items against a constraint
