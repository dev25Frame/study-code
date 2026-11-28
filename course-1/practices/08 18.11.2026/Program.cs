using static System.Console;

// 1

SayHello();
SayHello();
SayHello();

static void SayHello() {
    WriteLine("Привет, мир!");
}

// 2

Greet("Adolf");
Greet("Stalin");
Greet("Lenin");

static void Greet(string name) {
    WriteLine($"Привет, {name}!");
}

// 3 
PrintPerson("Mihail", 24, "GDR");
PrintPerson("", 14, "Казань");

static void PrintPerson(string name, int age, string city)
{
    WriteLine($"Имя: {name} Возраст: {age} Город: {city}");
}