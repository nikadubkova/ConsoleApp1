using System;

class Animal
{
    public string Name { get; set; }
    public string Breed { get; set; }
}

class Program
{
    static void Main()
    {
        Animal a = new Animal { Name = "Барсик", Breed = "Кот" };
        Console.WriteLine(a.Name);
    }
}
