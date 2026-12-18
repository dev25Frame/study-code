public class Product
{
    private decimal _price;
    private int _stock;

    public string Name {get; private set;}

    public int Stock => _stock;

    public Product (string name, decimal price, int stock)
    {
        Name = name;
        Price = price;
        _stock = stock;
    }

    public decimal Price
    {
        get => _price;
        set
        {
            if (value > 0)
            {
                _price = value;
            }
            else
            {
               Console.WriteLine("!!!"); 
            }
        }
    }

    public bool Sell(int count)
    {
        if (_stock >= count)
        {
            _stock -= count;
            return true;
        } 
        else { return false;}
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Товар: {Name}, Цена: {Price}, Остаток: {Stock}."); 
    }
}