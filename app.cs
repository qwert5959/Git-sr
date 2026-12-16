using System;

class App
{
    static void Main()
    {
        Console.WriteLine("Калькулятор v2.0-FINAL");

        Console.Write("Введите первое число: ");
        int a = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите второе число: ");
        int b = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите операцию (+, -, *): ");
        string op = Console.ReadLine();

        int result = 0;

        if (op == "+")
        {
            result = a + b;
        }
        else if (op == "-")
        {
            result = a - b;
        }
        else if (op == "*")
        {
            result = a * b;
        }
        else
        {
            Console.WriteLine("Неизвестная операция!");
            return;
        }

        Console.WriteLine("Результат: " + result);
    }

    static int Subtract(int a, int b)
    {
        return a - b;
    }
}
