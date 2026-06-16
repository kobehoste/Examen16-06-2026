
using ExamenJuni;
namespace TestProject;

[TestClass]
public sealed class Unittest1
{
    [TestMethod]
    public void DogSoundTest()
    {
        Dog dog = new Dog("Max", 5, "Labrador");

        Assert.AreEqual("Woof!", dog.MakeSound());
    }

    [TestMethod]
    public void CatSoundTest()
    {
        Cat cat = new Cat("Luna", 3, true);

        Assert.AreEqual("Meow!", cat.MakeSound());
    }
}