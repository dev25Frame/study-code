Character[] heroes =
{
    new Warrior {Name = "Warrior", Health = 100},
    new Mage {Name = "Mage", Health = 100},
    new Archer {Name = "Archer", Health = 100},
};

var Boss = new Character{Name = "Boss", Health = 100};

int rounds = 0;

while (Boss.Health > 0)
{
    rounds++;
    foreach (var hero in heroes)
    {
        if (Boss.Health <= 0)
        {
            break;
        }

        Boss.Health -= hero.Attack();
        if (Boss.Health < 0)
        {
            Boss.Health = 0;
        }

        Console.WriteLine($"{hero.Name} атаковал. Осталось {Boss.Health} здоровья у босса");
    }
}

Console.WriteLine($"Потребовалось раундов: {rounds}");
