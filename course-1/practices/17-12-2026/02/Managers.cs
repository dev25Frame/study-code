public class Manager : Employee
{
    public const decimal Multiplier = 1.5m;

    public Manager(string name, decimal baseSalary) : base(name, baseSalary) { }

    public override decimal GetSalary()
    {
        return BaseSalary * Multiplier;
    }
}