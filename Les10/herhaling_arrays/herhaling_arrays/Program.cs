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

            // alternatief: if (dayNumber >= 1 && dayNumber <= weekdays.Length)
            if (dayNumber < 1 || dayNumber > weekdays.Length)
            {
                Console.WriteLine("Dat is geen geldig cijfer, kies 1, 2 of 3");
            }
            else
            {
                Console.WriteLine("De gekozen dag is: "
                               + weekdays[dayNumber - 1]); // -1 omdat arrays altijd op index 0 starten
            }

            // voorbeeld 2: array stap voor stap opvullen
            int[] scores; // declareren of 'aanmaken' van de array
            scores = new int[3]; // initialiseren van een 'lege' array met drie indexes

            // variabele om index bij te houden
            int index = 0;

            // eerste cijfer opslaan in array
            scores[index] = 15;

            // index verhogen
            index++;

            // tweede cijfer opslaan in array
            scores[index] = 8;

            index++;
            scores[index] = 19;

            // toon alle elementen uit de array met foreach
            foreach (var number in scores)
            {
                int position = Array.IndexOf(scores, number) + 1;
                Console.WriteLine("cijfer " + position + ": " + number);
            }

            // toon alle elementen uit de array met for
            for (int i = 0; i < scores.Length; i++)
            {
                int position = i + 1;
                Console.WriteLine("cijfer " + position + ": " + scores[i]);
            }

            Console.WriteLine(scores.Sum()); // som
            Console.WriteLine(scores.Average()); // gemiddelde
            Console.WriteLine(scores.Max()); // grootste cijfer
            Console.WriteLine(scores.Min()); // kleinste cijfer
        }
    }
}
