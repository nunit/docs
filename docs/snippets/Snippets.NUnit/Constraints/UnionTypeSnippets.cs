using System.Runtime.CompilerServices;
using NUnit.Framework;

#pragma warning disable NUnit2023 // NUnit.Analyzers 4.16 does not know that a union value type can be null for Is.Null

namespace Snippets.NUnit.Constraints;

public class UnionTypeSnippets
{
    #region UnionTypeDeclaration
    public record Cat(string Name);
    public record Dog(string Name);

    public union Pet(Cat, Dog);
    #endregion

    #region CustomUnionTypeDeclaration
    // NUnit recognizes a custom union type by the [Union] attribute, a public `object Value` property
    // and one public single-parameter constructor for each member type
    [Union]
    public sealed class Shape
    {
        public Shape(double radius) => Value = radius;
        public Shape(string name) => Value = name;

        public object? Value { get; }
    }
    #endregion

    #region UnionTypeConstraintExamples
    [Test]
    public void TypeConstraintsTestTheValueInTheUnion()
    {
        Pet pet = new Cat("Tom");

        // Is.InstanceOf, Is.TypeOf and Is.AssignableTo test the value the union holds
        Assert.That(pet, Is.InstanceOf<Cat>());
        Assert.That(pet, Is.TypeOf<Cat>());
        Assert.That(pet, Is.AssignableTo<Cat>());
        Assert.That(pet, Is.Not.InstanceOf<Dog>());

        // A member type is assignable to the union type
        Assert.That(new Dog("Rex"), Is.AssignableTo<Pet>());

        // Is.AssignableFrom tests the union type itself: it can be created from each member type
        Assert.That(pet, Is.AssignableFrom<Cat>());
        Assert.That(pet, Is.AssignableFrom<Dog>());

        // Custom union types work the same way
        Assert.That(new Shape(2.5), Is.TypeOf<double>());
    }
    #endregion

    #region UnionNullDefaultExamples
    [Test]
    public void NullAndDefaultTestTheValueInTheUnion()
    {
        Pet empty = default;
        Pet pet = new Dog("Rex");

        // A union that holds no value is null and default, even though the union exists
        Assert.That(empty, Is.Null);
        Assert.That(empty, Is.Default);

        Assert.That(pet, Is.Not.Null);
        Assert.That(pet, Is.Not.Default);
    }
    #endregion
}
