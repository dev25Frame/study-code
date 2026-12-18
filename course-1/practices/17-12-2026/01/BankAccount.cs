public class BankAccount
{
    public string Owner {get; private set;}
    public decimal Balance { get; private set; }
    
    public BankAccount (string name, decimal balance)
    {
        Owner = name;
        Balance = balance;
    }
    public void Deposit(decimal sum)
    {
    if(sum > 0) {
        Balance += sum;
        }
        else
        {
            Console.WriteLine("Введите положительное число");
        }
    }

    public bool Withdraw(decimal sum)
    {
        if (Balance >= sum )
        {
            Balance -= sum;
            return true;
        }
        else
        {
            Console.WriteLine("Недостаточно средств");
            return false;
        }
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Владелец: {Owner}, Баланс: {Balance}");
    }
}