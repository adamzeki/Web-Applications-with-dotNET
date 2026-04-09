using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Input a: ");
            double? a = double.Parse(Console.ReadLine());
            if (a == null) a = 0;

            Console.Write("Input b: ");
            double? b = double.Parse(Console.ReadLine());
            if (b == null) b = 0;

            Console.Write("Input c: ");
            double? c = double.Parse(Console.ReadLine());
            if(c == null) c = 0;

            (int? solCount, double? x1, double? x2) result = solveEquation((double)a, (double)b, (double)c);

            switch(result.solCount)
            {
                case 0:
                    Console.WriteLine("No solutions");
                    break;
                case 1:
                    Console.WriteLine("One solution. x={0}", result.x1);
                    break;
                case 2:
                    Console.WriteLine($"Two solutions. x1={result.x1} x2={result.x2}");
                    break;
                case null:
                    Console.WriteLine("Infinite solutions");
                    break;
            }
        }

        static (int? solCount, double? x1, double? x2) solveEquation(double a, double b, double c)
        {
            if (a == 0)
            {
                if (b == 0)
                {
                    if(c == 0)
                    {
                        return (null, null, null);
                    }
                    return (0, null, null);
                }
                double x = -c / b;
                return (1, x, null);
            }
            double delta = b * b - 4 * a * c;

            if (delta < 0)
            {
                return (0, null, null);
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                return (1, x, null);
            }
            else
            {
                double sqrtDelta = Math.Sqrt(delta);
                double x1 = (-b - sqrtDelta) / (2 * a);
                double x2 = (-b + sqrtDelta) / (2 * a);
                return (2, x1, x2);
            }
        }
    }
}
