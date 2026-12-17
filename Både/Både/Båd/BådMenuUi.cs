using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

class BådMenuUI
{
    public static List<Båd> både = new List<Båd>
{
    new Båd("Havfruen", "Optimist", BådType.Jolle, "DK-1024", "Ingen motor", 2.3, 1.1, 0.15, 2020),
    new Båd("Nordlys", "Hanse 385", BådType.Kølbåd, "DK-2048", "Yanmar diesel 30 hk", 11.4, 3.9, 1.95, 2018),
    new Båd("Solstrålen", "Lagoon 42", BådType.Katamaran, "DK-3096", "2 x Yanmar diesel 45 hk", 12.8, 7.7, 1.25, 2021),
    new Båd("Blå Lyn", "Bella 620", BådType.Motorbåd, "DK-4120", "Mercury benzin 150 hk", 6.2, 2.3, 0.85, 2019),
    new Båd("Havblik", "LM 30", BådType.Motorsejler, "DK-5182", "Volvo Penta diesel 28 hk", 9.3, 3.0, 1.2, 1985)

}; 

    public static List<Booking> bookinger = new List<Booking>();




    public static bool Kør()
    {

        bool programKørende = true;

        while (programKørende)
        {
            Console.WriteLine("=== Hillerød Sejlklub ===");
            Console.WriteLine("1. Registrer båd");
            Console.WriteLine("2. Vis alle både");
            Console.WriteLine("3. Tilføj logpost til båd");
            Console.WriteLine("4. Book en båd");
            Console.WriteLine("5. Vis bookinger");
            Console.WriteLine("6. Begivenheder");
            Console.WriteLine("7. Tilbage til loginsiden");
            Console.WriteLine("0. Afslut");
            Console.Write("Valg: ");

            string valg = Console.ReadLine()?.Trim();

            try
            {
                switch (valg)
                {
                    case "1":
                        BådService.RegistrerBåd();
                        break;
                    case "2":
                        BådService.VisAlleBåde();
                        break;
                    case "3":
                        BådService.TilføjLog();
                        break;
                    case "4":
                        Booking.BookBåd();
                        break;
                    case "5":
                        Booking.VisBookinger();
                        break;
                    case "6":
                        BegivenhedUI begivenhedUI = new BegivenhedUI();
                        begivenhedUI.StartBegivenhedManager();
                        break;
                    case "7":
                        return true; // tilbage til loginsiden
                    case "0":
                        programKørende = false;
                        continue;
                    default:
                        Console.WriteLine("Ugyldigt valg. Vælg et tal fra menuen.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nDer opstod en fejl: {ex.Message}");
            }

            Hjælpemetoder.VentPåTast();
        }
        Console.WriteLine();

        return false; // afslut programmet

    }


}
 





