uint[] balls = {4, 5, 3, 2, 5, 4, 4};

uint sum = 0;
int five = 0;
int two = 0;

foreach(uint ball in balls)
{
    sum += ball;

    if(ball == 5)
    {
        five++;
    }
    if(ball == 2)
    {
        two++;
    }
}

double average = (double)sum / balls.Length;

Console.WriteLine("Средний балл: " + average);
Console.WriteLine("Пятерок: " + five);
Console.WriteLine("Двоек: " + two);

// 2

int[] nums = {3, 7, 1, 9, 4};

Console.WriteLine("Прямой порядок:");
for(int i = 0; i < nums.Length; i++)
{
    Console.Write(nums[i] + " ");
}

Console.WriteLine();
Console.WriteLine("Обратный порядок:");
for(int i = nums.Length - 1; i >= 0; i--)
{
    Console.Write(nums[i] + " ");
}
Console.WriteLine();

// 3

for(int i = 1; i <= 20; i++)
{
    if(i % 2 != 0)
    {
        continue;
    }

    Console.Write(i + " ");
}
Console.WriteLine();

// 4

string pass = "nix-cstd00";
bool check = false;

for(int i = 0; i < 3; i++)
{
    Console.Write("Введите пароль: ");
    string vvod = Console.ReadLine();

    if(vvod == pass)
    {
        Console.WriteLine("Доступ разрешен");
        check = true;
        break;
    }
    else
    {
        Console.WriteLine("Неверно");
    }
}

if(check == false)
{
    Console.WriteLine("Доступ запрещён");
}