using Både;
using System;
using System.Collections.Generic;
using System.Text;



public class BådService
{


    public static void RegistrerBåd()
    {
        Console.WriteLine("--- Registrer ny båd ---");

        string navn = LæsUniktNavn();
        string model = Hjælpemetoder.LæsTekst("Model: ");
        BådType type = LæsBådType();
        string sejlnummer = LæsUniktSejlnummer();
        string motor = Hjælpemetoder.LæsTekst("Motoroplysninger: ");
        double længde = Hjælpemetoder.LæsDouble("Længde (m): ");
        double bredde = Hjælpemetoder.LæsDouble("Bredde (m): ");
        double dybgang = Hjælpemetoder.LæsDouble("Dybgang (m): ");
        int byggeår = Hjælpemetoder.LæsÅrstal("Byggeår: ");

        Båd nyBåd = new Båd(navn, model, type, sejlnummer, motor, længde, bredde, dybgang, byggeår);
        BådMenuUI.både.Add(nyBåd);

        Console.Write("Vil du tilføje en logpost til båden? (1 = Ja / 2 = Nej): ");

        while (Console.ReadLine()?.Trim() == "1")
        {
            Hjælpemetoder.TilføjLogTilBåd(nyBåd);
            Console.Write("Tilføj endnu en logpost? (1 = Ja / 2 = Nej): ");
        }

        Console.WriteLine("\nBåden er registreret:\n");
        Console.WriteLine(nyBåd);
    }


    public static void VisAlleBåde()
    {
        if (BådMenuUI.både.Count == 0)
        {
            Console.WriteLine("Der er ingen registrerede både.");
            return;
        }

        foreach (Båd b in BådMenuUI.både)
        {
            Console.WriteLine(b);
            Console.WriteLine();
        }
    }


    static string LæsUniktNavn()
    {
        while (true)
        {
            string navn = Hjælpemetoder.LæsTekst("Navn: ");
            if (!BådMenuUI.både.Any(b => b.Navn.Equals(navn, StringComparison.OrdinalIgnoreCase)))
                return navn;

            Console.WriteLine("Der findes allerede en båd med det navn.");
        }
    }



    static string LæsUniktSejlnummer()
    {
        while (true)
        {
            string sejlnummer = Hjælpemetoder.LæsTekst("Sejlnummer: ");
            if (!BådMenuUI.både.Any(b => b.SejlNummer.Equals(sejlnummer, StringComparison.OrdinalIgnoreCase)))
                return sejlnummer;

            Console.WriteLine("Der findes allerede en båd med det sejlnummer.");
        }
    }
    static BådType LæsBådType()
    {
        Console.WriteLine("Vælg bådtype:");
        foreach (BådType t in Enum.GetValues(typeof(BådType)))
        {
            Console.WriteLine($"  {(int)t + 1}: {t}");
        }

        while (true)
        {
            Console.Write("Valg: ");
            if (int.TryParse(Console.ReadLine(), out int valg) && Enum.IsDefined(typeof(BådType), valg - 1))
                return (BådType)valg - 1;

            Console.WriteLine("Ugyldigt valg.");
        }
    }

    public static void TilføjLog()
    {

        Båd båd = null;

        while (båd == null)
        {

            string sejlnummer = Hjælpemetoder.LæsTekst("Sejlnummer (eller 0 for at gå tilbage): ");
            if (sejlnummer == "0")
                return;

            båd = BådMenuUI.både.FirstOrDefault(b => b.SejlNummer.Equals(sejlnummer, StringComparison.OrdinalIgnoreCase));

            if (båd == null)
            {
                Console.WriteLine("Båden findes ikke.");
                return;
            }

            Hjælpemetoder.TilføjLogTilBåd(båd);


        }
    }


}