using System;

class PowerCalculator
{
    public static void Main()
    {
        Console.Write("Введите основание: ");
        if (!int.TryParse(Console.ReadLine(), out int baseNum))
        {
            Console.WriteLine("Ошибка: некорректное основание");
            return;
        }

        Console.Write("Введите степень (целое, >= 0): ");
        if (!int.TryParse(Console.ReadLine(), out int exponent) || exponent < 0)
        {
            Console.WriteLine("Ошибка: степень должна быть целым неотрицательным числом");
            return;
        }

        try
        {
            long result = Power(baseNum, exponent);
            Console.WriteLine($"Результат: {result}");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Ошибка: переполнение при вычислении степени");
        }
    }

    public static long Power(int baseNum, int exponent)
    {
        long result = 1;

        checked
        {
            for (int i = 0; i < exponent; i++)
            {
                result *= baseNum;
            }
        }

        return result;
    }
}