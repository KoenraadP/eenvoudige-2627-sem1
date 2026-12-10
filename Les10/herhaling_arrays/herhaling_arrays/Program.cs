using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace herhaling_arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // voorbeeld 1: dag tonen
            string[] weekdays = { "maandag", "dinsdag", "woensdag" };

            Console.WriteLine("Geef een dagnummer in van 1-3");
            int dayNumber = Convert.ToInt32(Console.ReadLine());


            if (dayNumber < 1 || dayNumber > weekdays.Length)
            {
                Console.WriteLine("Dat is geen geldig cijfer, kies 1, 2 of 3");
            }
            else
            {
                Console.WriteLine("De gekozen dag is: "
                               + weekdays[dayNumber - 1]); // -1 omdat arrays altijd op index 0 starten
            }

        }
    }
}
