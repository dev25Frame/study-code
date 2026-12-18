public class Employee
{
    public string Name {get; set;}
    public decimal BaseSalary {get; private set;}

    public Employee(string name, decimal baseSalary)
    {
        Name = name;
        BaseSalary = baseSalary;
    }
    public virtual decimal GetSalary()
    {
        return BaseSalary;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"{Name}, зарплата: {GetSalary()}");
    }
}