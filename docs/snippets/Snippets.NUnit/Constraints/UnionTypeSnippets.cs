using System.Runtime.CompilerServices;
using NUnit.Framework;

namespace Snippets.NUnit.Constraints;

public class UnionTypeSnippets
{
    #region UnionTypeDeclaration
    public record Cat(string Name);
    public record Dog(string Name);

    // In C# 15, `public union Pet(Cat, Dog);` generates a type like this one.
    // NUnit recognizes a union type by the [Union] attribute, a public `object Value` property
    // and one public single-parameter constructor for each member type.
    [Union]
    public sealed class Pet
    {
        public Pet(Cat cat) => Value = cat;
        public Pet(Dog dog) => Value = dog;
        public Pet() => Value = null;

        public object? Value { get; }
    }
    #endregion

    #region UnionTypeConstraintExamples
    [Test]
    public void TypeConstraintsTestTheValueInTheUnion()
    {
        var pet = new Pet(new Cat("Tom"));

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
    }
    #endregion

    #region UnionNullDefaultExamples
    [Test]
    public void NullAndDefaultTestTheValueInTheUnion()
    {
        var empty = new Pet();
        var pet = new Pet(new Dog("Rex"));

        // A union that holds no value is null and default, even though the union object exists
        Assert.That(empty, Is.Null);
        Assert.That(empty, Is.Default);

        Assert.That(pet, Is.Not.Null);
        Assert.That(pet, Is.Not.Default);
    }
    #endregion
}
