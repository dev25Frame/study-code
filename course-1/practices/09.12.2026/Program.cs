public abstract class Shape
{
    public abstract string Name {get; set;}
    public abstract var GetArea();
    public void Print()
    {
    Console.WriteLine($"{Name}: площадь = {GetArea()}");    
    }
}

public class Circle : Shape
{
    public double Radius 
}