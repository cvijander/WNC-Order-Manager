using System;
using System.Collections.Generic;
using System.Text;

namespace WNCApplicationFinal
{
    internal class TimeData
    {
        public static string TimeOfSendingPackages(string wncNumber)
        {
            DayOfWeek today = DateTime.Now.DayOfWeek;
            int timeNow = DateTime.Now.Hour;


            if (today == DayOfWeek.Saturday || today == DayOfWeek.Sunday || (today == DayOfWeek.Friday && timeNow >= 15))
            {
                return "u ponedeljak";
            }

            if (timeNow >= 0 && timeNow < 11)
            {
                return "danas";
            }

            if (timeNow >= 11 && timeNow < 15)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Paznja] Porudbina {wncNumber} je stigla u spicu {DateTime.Now.ToString("HH:mm")}");
                Console.WriteLine("Odaberite opciju za ovog kupca:");
                Console.WriteLine("1 - Paket ide danas ");
                Console.WriteLine("2 - Paket ide sutra ");
                Console.ResetColor();

                string choice = Console.ReadLine().ToLower().Trim();

                if (choice == "1")
                {
                    return "danas";
                }
                else
                {
                    return "sutra";
                }
            }

            return "sutra";
        }
    }
}
