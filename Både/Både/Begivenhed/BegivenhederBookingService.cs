using System;
using System.Collections.Generic;
using System.Text;


internal class BegivenhederBookingService
{
    public List<Begivenhed> begivenhederListe = new();
    public List<BegivenhedBooking> bookings = new();

    public void tilføjBegivenhed(Begivenhed nyBegivenhed)
    {
        begivenhederListe.Add(nyBegivenhed);
    }

    public void VisBegivenhed()
    {
        foreach (var b in begivenhederListe)
        {
            Console.WriteLine($"ID: {b.BegivenhedNavn}, Dato: {b.Begivenhed_dato}, Beskrivelse: {b.Beskrivelse}");
        }
    }

    public void tilmeldning(string deltagernavn, int begivenhedID)
    {
        bookings.Add(new BegivenhedBooking
        {
            medlem_navn = deltagernavn,
            begivenheder = GetByID(begivenhedID)
        });
        Console.WriteLine("Tilmeldning successful");
    }

    public Begivenhed GetByID(int id)
    {
        return begivenhederListe.FirstOrDefault(begivenhed => begivenhed.begivenhed_ID == id);
    }

}

