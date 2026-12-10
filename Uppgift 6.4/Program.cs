
using System;
using System.Collections.Generic;
namespace Uppgift_6._4
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            HashSet<int> lotter = new HashSet<int>();

            Console.WriteLine("Hur många lotter ska dras?");
            int antal = int.Parse(Console.ReadLine());

            if (antal < 1 || antal > 1000)
            {
                Console.WriteLine("Du måste välja mellan 1 och 1000 lotter.");
            }
            else
            {
                while (lotter.Count < antal)
                {
                    int nummer = random.Next(1, 1001);

                    lotter.Add(nummer);
                }

                Console.WriteLine("Dragna lottnummer:");

                foreach (int nummer in lotter)
                {
                    Console.WriteLine(nummer);
                }
            }
        }
    }
}
