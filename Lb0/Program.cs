using System;

class Program
{
    static void Main()
    {
        Console.Write("Первое число: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Второе число: ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.Write("Операция (+ или -): ");
        string op = Console.ReadLine();

        if (op == "+") Console.WriteLine("Сумма: " + (a + b));
        if (op == "-") Console.WriteLine("Разность: " + (a - b));

        Console.ReadKey();
    }
}