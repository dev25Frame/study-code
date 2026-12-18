public class Developer : Employee
{
    public const decimal Multiplier = 1.2m;
    
    public Developer(string name, decimal baseSalary) : base(name, baseSalary) { }

    public override decimal GetSalary()
    {
        return BaseSalary * Multiplier;
    }
}