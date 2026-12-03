using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace saving_console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal totalAmount = 120;
            decimal savingPerWeek = 25;

            decimal saved = 0;
            int weeks = 0;

            while (saved < totalAmount)
            {
                weeks++;
                saved += savingPerWeek;
                Console.WriteLine("Week "
                                    + weeks
                                    + ": "
                                    + saved);
            }

            weeks = 0;

            for (decimal i = savingPerWeek; i < totalAmount + savingPerWeek; i+= savingPerWeek)
            {
                weeks++;
                Console.WriteLine("Week "
                                    + weeks
                                    + ": "
                                    + i);
            }
        }
    }
}
