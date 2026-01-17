
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        double h = 0;
        for (int i = 1; i <= n; i++)
        {
            Console.Write($"Введите soprotivlenie {i}: ");
            double z = double.Parse(Console.ReadLine());
            h += 1 / z;
        }
        double c = 1 / h;
        Console.WriteLine($"{c:F2}");
    }
}