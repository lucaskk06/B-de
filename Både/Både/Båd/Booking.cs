using System;
using System.Collections.Generic;
using System.Text;


    public class Booking
    {

    public Båd Båd { get; set; }
    public string Destination { get; set; }
    public DateTime Tidspunkt { get; set; }

    public Booking(Båd båd, string destination, DateTime tidspunkt)
    {
        Båd = båd;
        Destination = destination;
        Tidspunkt = tidspunkt;
    }

    public override string ToString()
    {
        return $"{Tidspunkt:dd-MM-yyyy HH:mm}  {Båd.Navn} ({Båd.SejlNummer})  til {Destination}";
    }

    public static void BookBåd()
    {
        Console.WriteLine("--- Book en båd ---");

        Båd båd = null;
        while (båd == null)
        {
            string sejlnummer = Hjælpemetoder.LæsTekst("Sejlnummer (eller 0 for at gå tilbage): ");

            if (sejlnummer == "0")
                return;

            båd = BådMenuUI.både.FirstOrDefault(b => b.SejlNummer.Equals(sejlnummer, StringComparison.OrdinalIgnoreCase));

            if (båd == null)
                Console.WriteLine("Båden findes ikke. Prøv igen.");
        }

        string destination = Hjælpemetoder.LæsTekst("Hvor vil du sejle hen? ");
        DateTime tidspunkt = Hjælpemetoder.LæsDatoTidBooking("Hvornår? (dd-MM-yyyy HH:mm): ");

        BådMenuUI.bookinger.Add(new Booking(båd, destination, tidspunkt));

        Console.WriteLine("\nBookingen er oprettet:");
        Console.WriteLine(BådMenuUI.bookinger.Last());
    }

    public static void VisBookinger()
    {
        if (BådMenuUI.bookinger.Count == 0)
        {
            Console.WriteLine("Der er ingen bookinger.");
            return;
        }

        foreach (Booking b in BådMenuUI.bookinger.OrderBy(b => b.Tidspunkt))
        {
            Console.WriteLine(b);
        }
    }



}






    

