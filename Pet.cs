namespace ExamenJuni;
using Figgle;
public abstract class Pet
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Pet(string name, int age)
    {
        this.Name = name;
        this.Age = age;
    }

    public abstract string MakeSound();
   
}