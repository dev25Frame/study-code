while(true)
{
    Console.Write("Введите выражение (или exit): ");
    string input = Console.ReadLine();

    if(input == "exit")
    {
        Console.WriteLine("Программа завершена");
        break;
    }


    if(string.IsNullOrWhiteSpace(input))
    {
        continue;
    }

    string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if(parts.Length != 3)
    {
        Console.WriteLine("Неверный ввод");
        continue;
    }

    if(!double.TryParse(parts[0], out double a) || !double.TryParse(parts[2], out double b))
    {
        Console.WriteLine("Нужно ввести числа");
        continue;
    }

    string op = parts[1];
    double res = 0;
    bool ok = true;
    
    switch(op)
    {
        case "+":
            res = Add(a, b);
            break;
        case "-":
            res = Subtract(a, b);
            break;
        case "*":
            res = Multiply(a, b);
            break;
        case "/":
            if(b == 0)
            {
                Divide(a, b);
                ok = false;
            }
            else
            {
                res = Divide(a, b);
            }
            break;
        default:
            Console.WriteLine("Неизвестный знак");
            ok = false;
            break;
    }
}

static double Add(double a, double b)
{
    return a + b;
}

static double Subtract(double a, double b)
{
    return a - b;
}

static double Multiply(double a, double b)
{
    return a * b;
}

static double Divide(double a, double b)
{
    if(b == 0) Console.WriteLine("На ноль делить нельзя");

    return a / b;
}