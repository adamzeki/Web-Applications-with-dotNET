using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace List6Soulutions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            (string name, string surname, int age, double pay) newTuple = ("John", "Smith", 20, 1234.56);

            var anon = new { name = "John", surname = "Smith", age = 20, pay = 1234.56 };

            Task1(newTuple);
            Console.WriteLine("==========================================");
            var @class = new { name = "John", surname = "Smith", age = 20, pay = 1234.56 };
            Console.WriteLine($"{@class.name} {@class.surname}, age: {@class.age}, pay: {@class.pay}");
            Console.WriteLine("==========================================");
            Task3();
            Console.WriteLine("==========================================");
            Task4(anon);
            Console.WriteLine("==========================================");
            Task5();
            Console.WriteLine("==========================================");
            Task6();
        }

        static void Task1((string name, string surname, int age, double pay) paramTuple)
        {
            string newName;
            string newSurname;
            int newAge;
            double newPay;
            (newName, newSurname, newAge, newPay) = paramTuple;
            Console.WriteLine($"Access by name: {paramTuple.name} {paramTuple.surname}, age: {paramTuple.age}, pay: {paramTuple.pay}");
            Console.WriteLine($"Access by item number: {paramTuple.Item1} {paramTuple.Item2}, age: {paramTuple.Item3}, pay: {paramTuple.pay}");
            Console.WriteLine($"Access by writing tuple into previously declared variables: {newName} {newSurname}, age: {newAge}, pay: {newPay}");
        }

        static void Task3()
        {
            int[] intArr = { 9, 3, 7, 4, 5 };
            Console.WriteLine(string.Join(", ", intArr));
            Console.WriteLine(intArr.Length);
            Console.WriteLine(Array.TrueForAll(intArr, el => el < 6));
            Array.Sort(intArr);
            Console.WriteLine(string.Join(", ", intArr));
            Console.WriteLine(Array.FindIndex(intArr, el => el >=6));
            Console.WriteLine(Array.FindLast(intArr, el => el >= 6));
            Console.WriteLine(string.Join(", ", Array.FindAll(intArr, el => el < 6)));
            Array.Reverse(intArr);
            Console.WriteLine(string.Join(", ", intArr));
        }

        static void Task4(dynamic anon)
        {
            Console.WriteLine($"Accessed from anonymous variable: {anon.name} {anon.surname}, age:{anon.age}, pay:{anon.pay}");
        }
        static void Task5()
        {
            DrawCard("John", "Smith", '=', 1, 20);
            Console.WriteLine();
            DrawCard("Hello");
            Console.WriteLine();
            DrawCard("Ryszard", frameSign: 'O', minWidth: 8);
            Console.WriteLine();
        }

        static void Task6()
        {
            var result = CountMyTypes(2, 3, -4, 4.6, 1.2, "asd", 'a', 'b', 0.1234, 0, 'z', "asdasdasdads", "yooooooo");
            Console.WriteLine($"Even ints: {result.evenInts}, doubles: {result.doubleCount}, strings over 5 characters: {result.stringCount}, others: {result.otherCount}");
        }

        static void DrawCard(string firstLine, string secondLine = "Smith", char frameSign = 'X', int frameWidth = 2, int minWidth = 12)
        {
            void writeChar(char c, int n, bool newLine = false)
            {
                string retStr = "";
                for(int i = 0; i < n; i++)
                {
                    retStr += c;
                }
                if (!newLine) Console.Write(retStr);
                else Console.WriteLine(retStr);
            }

            void writeHorizontalBorder(int length)
            {
                for(int i = 0; i < frameWidth; i++)
                {
                    writeChar(frameSign, length, newLine: true);
                }
            }

            void writeText(string text, int length)
            {
                int whiteSpace = length - text.Length - 2 * frameWidth;

                writeChar(frameSign, frameWidth);
                writeChar(' ', whiteSpace / 2);
                Console.Write(text);
                if (whiteSpace % 2 == 0) writeChar(' ', whiteSpace / 2);
                else writeChar(' ', (whiteSpace + 1) / 2);
                writeChar(frameSign, frameWidth, newLine: true);
            }

            int width = Math.Max(minWidth, Math.Max(firstLine.Length, secondLine.Length) + 2 * frameWidth);
            int height = 2 * frameWidth + 2;

            writeHorizontalBorder(width);
            writeText(firstLine, width);
            writeText(secondLine, width);
            writeHorizontalBorder(width);
        }

        static (int evenInts, int doubleCount, int stringCount, int otherCount) CountMyTypes (params Object[] tab)
        {
            int evenInts = 0, doubleCount = 0, stringCount = 0, otherCount = 0;
            foreach (var item in tab)
            {
                switch(item)
                {
                    case int n when n % 2 == 0:
                        evenInts++;
                        break;
                    case double n:
                        doubleCount++;
                        break;
                    case string s when s.Length > 4:
                        stringCount++;
                        break;
                    case int n:
                    case string s:
                        break;
                    default:
                        otherCount++;
                        break;
                }
            }
            return (evenInts, doubleCount, stringCount, otherCount);
        }
    }
}
