namespace ExamenJuni;

public class Cat:Pet
{
    private bool inDoorCat;

    public Cat(string name, int age, bool inDoorCat) : base(name, age)
    {
        this.inDoorCat = inDoorCat;
    }
    
    public override string MakeSound()
    {
        return "Meow!";
    }
}