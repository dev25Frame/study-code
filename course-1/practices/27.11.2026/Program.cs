using System.Drawing;

Dog dog = new Dog { Name = "Adolf" };
dog.Eat();
dog.Bark();
dog.Speak();

Cat cat = new Cat { Name = "Thevs" };
cat.Eat();
cat.Meow();
cat.Speak();

class Animal
{
    public string Name { get; set; }

    public void Eat()
    {
        Console.WriteLine("Животное ест.");
    }

    public virtual void Speak()
    {
        Console.WriteLine("Животное издаёт звук");
    }
}

class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine("Собака лает.");
    }

    public override void Speak()
    {
        Console.WriteLine("Собака говорит: Гав-гав!");
    }
}

class Cat : Animal
{
    public void Meow()
    {
        Console.WriteLine("Кошка мяукает.");
    }

    public override void Speak()
    {
        Console.WriteLine("Кошка говорит: Мяу!");
    }
}