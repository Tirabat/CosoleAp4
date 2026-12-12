using System.Threading.Channels;

static void Task1()
{
    int a = ReadInt("Сколько чисел: ");
    int sum = 0;
    double middle = 0;

    for (int i = 1; i <= a; i++)
    {
        int b = ReadInt($"Число {i}: ");
        sum += b;
    }
    middle = (double)sum / a;
    Console.Write($"Сумма = {sum} ");
    Console.Write($"Среднее = {middle}");
}

static void Task2()
{
    long a = ReadLong("Введите число факториала: ");
    long sum = 1;

    if (a <= 0)
    {
        Console.WriteLine("Число должно быть больше нуля");
        return;

    }
     
    for (long i = 1; i <= a; ++i)
    {
        sum *= i;
    }
    Console.WriteLine($"{a}! = {sum}");
}

static void Task3()
{
    int a = ReadInt("Введите число: ");

    for (int i = 1; i <= 10; i++)
    {
        Console.WriteLine($"{a} * {i} = {a * i}");
    }
}

static void Task4()
{
    int a = ReadInt("Введите первое число: ");
    int b = ReadInt("Введите второе число: ");
    int time = 0;

    if (a > b)
    {
        time = b;
        b = a;
        a = time;
    }
    else if (b == a)
    {
        Console.WriteLine("Введите другие числа");
    }

    for (int i = a; i <= b; i++)
    {
        if (i % 2 == 0) {
            Console.WriteLine($"{i} ");
        }
        else
        {
            continue;
        }
    }
}

static void Task5()
{
    int secret = 32;
    int score = 1;

    while (true)
    {
        int a = ReadInt("Угадайте число: ");
        if (a == secret)
        {
            Console.WriteLine("Верно!");
            break;
        }
        else if (a < secret)
        {
            Console.WriteLine("Больше");
            score++;
        }
        else
        {
            Console.WriteLine("Меньше");
            score++;
        }
    }

    Console.WriteLine($"Отгадано за {score} попыток");
}
static int ReadInt(string q)
{
    while (true)
    {
        Console.Write(q);
        string s = Console.ReadLine();

        if(int.TryParse(s, out int value))
        {
            return value;
        }

        Console.WriteLine("Это не число");
    }
}
static long ReadLong(string q)
{
    while (true)
    {

        Console.Write(q);
        string s = Console.ReadLine();

        if (long.TryParse(s, out long value))
        {
            return value;
        }

        Console.Write("Это не число");
    }
}

