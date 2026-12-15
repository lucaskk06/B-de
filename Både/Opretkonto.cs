using System;
using System.Collections.Generic;
using System.Text;
public class Opretkonto
{
    private MedlemsSystem system;

    public Opretkonto(MedlemsSystem medlemsSystem)
    {
        system = medlemsSystem;
    }

    public void OpretNyKonto()
    {
        Console.WriteLine("vil du oprette en konto? (Ja/Nej)");
        string Svar = Console.ReadLine();
        if (Svar.ToLower() == "ja")
        {
            Console.WriteLine(" ");
            Console.WriteLine("Okay, indtast venligst først et bruger navn");
            string navn = Console.ReadLine();

            Console.WriteLine("Fantastisk, indtast nu en adgangskode");
            string adgangskode = Console.ReadLine();
            Console.WriteLine(" ");

            int nytID = system.TilfoejMedlem(navn, adgangskode);
            Console.WriteLine("Din konto er nu oprettet, vil du se din konto? (Ja/Nej)");

            string SeKonto = Console.ReadLine();
            Console.WriteLine(" ");

            if (SeKonto.ToLower() == "ja")
            {
                system.VisMedlem(nytID);
                Console.WriteLine(" ");
            }
            else if (SeKonto.ToLower() == "nej")
            {
                Console.WriteLine("Du har valgt ikke at se din konto");
                Console.WriteLine(" ");
            }
        }
        else if (Svar.ToLower() == "nej")
        {
            Console.WriteLine("Du har valgt ikke at oprette en konto");
            Console.WriteLine(" ");
        }
    }
}