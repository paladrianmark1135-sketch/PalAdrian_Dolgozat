using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write($"Egy kg alama ara: ");
            int szam = int.Parse(Console.ReadLine());
            Console.Write("Hany kg almat veszel: ");
            int szam2 = int.Parse(Console.ReadLine());
            Console.WriteLine($"Enyi alma ara: {szam * szam2} korona");


           

            Console.ReadLine();
        }
    }
}
