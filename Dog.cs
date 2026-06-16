namespace ExamenJuni;

public class Dog : Pet, ITrainable
{
    private string breed;

    public Dog(string name, int age, string breed) : base(name, age)
    {
        this.breed = breed;
    }

    public override string MakeSound()
    {
        return "Woof!";
    }

    public string PerformTrick()
    {
        return "The dog gives a paw.";
    }
}