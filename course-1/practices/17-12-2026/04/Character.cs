public class Character
{
    public string Name {get; set;} 
    public int Health  {get; set;}

    public virtual int Attack()
    {
        return 10;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Имя: {Name}, Здоровье: {Health}."); 
    }
}