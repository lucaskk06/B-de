using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;


public static class Hjælpemetoder
{
    public static string LæsTekst(string spørgsmål)
    {
        while (true) 
        { 
        Console.WriteLine(spørgsmål);
            string input = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(input))
                return input;

            Console.WriteLine("Feltet må ikke være tomt.");
        }
    }
    

    public static double LæsDouble(string spørgsmål)
    {
        while (true)
        {
            Console.Write(spørgsmål);
            if (double.TryParse(Console.ReadLine(), out double værdi) && værdi > 0)
                return værdi;

            Console.WriteLine("Skriv et positivt tal, fx 4,2.");
        }
    }

    public static int LæsHeltal(string spørgsmål, int min, int max)
    {
        while (true)
        {
            Console.Write(spørgsmål);
            if (int.TryParse(Console.ReadLine(), out int værdi) && værdi >= min && værdi <= max)
                return værdi;

            Console.WriteLine($"Skriv et helt tal mellem {min} og {max}.");
        }
    }

    public static int LæsÅrstal(string spørgsmål)
    {
        while (true)
        {
            Console.Write(spørgsmål);
            if (int.TryParse(Console.ReadLine(), out int år) && år >= 1800 && år <= DateTime.Now.Year)
                return år;

            Console.WriteLine("Ugyldigt årstal.");
        }
    }


    public static LogType LæsLogType()
    {
        Console.WriteLine("Vælg type:");
        foreach (LogType t in Enum.GetValues(typeof(LogType)))
        {
            Console.WriteLine($"  {(int)t+1}: {t}");
        }

        while (true)
        {
            Console.Write("Valg: ");
            if (int.TryParse(Console.ReadLine(), out int valg) && Enum.IsDefined(typeof(LogType), valg-1))
                return (LogType)valg-1;

            Console.WriteLine("Ugyldigt valg.");
        }
    }

    public static void TilføjLogTilBåd(Båd båd)
    {
        LogType type = LæsLogType();
        string beskrivelse = LæsTekst("Beskrivelse (fx 'Rorpind knækket'): ");

        båd.TilføjLogPost(type, beskrivelse);
        Console.WriteLine("Logpost tilføjet.");
    }


    public static void VentPåTast()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("\nTryk på en tast for at fortsætte...");
        Console.ResetColor();
        Console.ReadKey(true);
    }



    public static DateTime LæsDatoTidBooking(string spørgsmål)
    {
        while (true)
        {
            Console.Write(spørgsmål);
            string input = Console.ReadLine()?.Trim();

            if (DateTime.TryParseExact(input, "dd-MM-yyyy HH:mm",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tidspunkt))
            {
                if (tidspunkt > DateTime.Now)
                    return tidspunkt;

                Console.WriteLine("Tidspunktet skal være i fremtiden.");
            }
            else
            {
                Console.WriteLine("Skriv datoen sådan her: 24-12-2026 14:00");
            }
        }
    }





}







