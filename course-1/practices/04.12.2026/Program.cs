// Шаг 4
var a = new Animal("Чип");
a.MakeSound();  // энергия уменьшается
a.Eat();        // энергия растёт
a.Rest();       // энергия растёт помалу

// Шаг 5
var d = new Dog("Шарик");
var c = new Cat("Мурка");
var e = new Elephant("Дамбо");
d.Bark();
c.Meow();
e.Trumpet();

// Шаг 6
Animal[] zoo =
{
    new Dog("Шарик"),
    new Cat("Мурка"),
    new Elephant("Дамбо"),
    new Animal("Неопознанный")
};

foreach (var animal in zoo)
{
    animal.MakeSound();
}

// Шаг 7
var zooPark = new Zoo(5);
zooPark.Add(new Dog("Рекс"));
zooPark.Add(new Cat("Снежок"));
zooPark.Add(new Elephant("Балу"));

Console.WriteLine("=== Звуки ===");
zooPark.MakeAllSounds();
Console.WriteLine("=== Кормим ===");
zooPark.FeedAll();
