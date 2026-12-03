using System;

class Program
{
    static void Main()
    {
        Console.Write("Первое число: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Второе число: ");
        double b = Convert.ToDouble(Console.ReadLine());

        // Обновил подсказку, чтобы было понятно, какие знаки можно вводить
        Console.Write("Операция (+ , - , * или /): ");
        string op = Console.ReadLine();

        if (op == "+") Console.WriteLine("Сумма: " + (a + b));
        if (op == "-") Console.WriteLine("Разность: " + (a - b));
        if (op == "*") Console.WriteLine("Произведение: " + (a * b));

        if (op == "/")
        {
            // Проверка, чтобы не делить на ноль
            if (b != 0)
                Console.WriteLine("Частное: " + (a / b));
            else
                Console.WriteLine("Ошибка: на ноль делить нельзя!");
        }

        Console.ReadKey();
    }
}