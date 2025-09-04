using System;

public class ClosestToAverage
{
    public static void Main(string[] args)
    {
        // Заданные значения
        double a = 10.5;
        double b = 20.1;
        double c = 5.3;

        // Расчёт среднего арифметического
        double average = (a + b + c) / 3.0;

        // Вычисление абсолютных разностей до среднего
        double diffA = Math.Abs(a - average);
        double diffB = Math.Abs(b - average);
        double diffC = Math.Abs(c - average);

        // Определение наименьшей разности
        double minDiff = Math.Min(diffA, Math.Min(diffB, diffC));

        // Определение, какое значение наиболее близко
        if (minDiff == diffA)
        {
            Console.WriteLine($"Среднее арифметическое: {average}");
            Console.WriteLine($"Наиболее близкое значение: a = {a}");
        }
        else if (minDiff == diffB)
        {
            Console.WriteLine($"Среднее арифметическое: {average}");
            Console.WriteLine($"Наиболее близкое значение: b = {b}");
        }
        else // minDiff == diffC
        {
            Console.WriteLine($"Среднее арифметическое: {average}");
            Console.WriteLine($"Наиболее близкое значение: c = {c}");
        }
    }
}