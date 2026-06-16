using ExamenJuni;
using Figgle;

class Program
{
    
        Console.WriteLine(FiggleFonts.Standard.Render("Huisdieren"));

        List<Pet> pets = new List<Pet>
        {
            new Dog("Max",   5, "Labrador"),
            new Dog("Rocky", 3, "Beagle"),
            new Cat("Luna",  3, true),
            new Cat("Nala",  6, false)
        };

        Console.WriteLine("Huisdieren");
        foreach (Pet pet in pets)
        {
            Console.WriteLine("Name : " + pet.Name);
            Console.WriteLine("Age  : " + pet.Age);
            Console.WriteLine("Sound: " + pet.MakeSound());
            Console.WriteLine();
        }

        Console.WriteLine("Play Scores");
        Random random = new Random();
        foreach (Pet pet in pets)
        {
            int score = random.Next(1, 11);
            Console.WriteLine(pet.Name + " gets play score " + score);
        }

        Console.WriteLine();

        Console.Write("Voer een leeftijd in: ");
        string input = Console.ReadLine();

        try
        {
            int age = int.Parse(input);
            Console.WriteLine("Leeftijd ingevoerd: " + age);
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid age.");
        }
}