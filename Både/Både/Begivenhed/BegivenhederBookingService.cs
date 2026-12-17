using System;
using System.Collections.Generic;
using System.Text;


public class BegivenhederBookingService
{
    
    public List<Begivenhed> begivenhederListe = new();
    public List<BegivenhedBooking> bookings = new();

    public void tilføjBegivenhed(Begivenhed nyBegivenhed)
    {
        begivenhederListe.Add(nyBegivenhed);
    }


    public bool tilmeldning(Medlem medlem, int begivenhedID)
    {
        var begivenhed = GetByID(begivenhedID);
        if (medlem == null || begivenhed == null)
        {
            return false;
        }

        bookings.Add(new BegivenhedBooking
        {
            medlem_navn = medlem.Navn,
            begivenheder = GetByID(begivenhedID)
        });

        return true;
    }

    public Begivenhed GetByID(int id)
    {
        return begivenhederListe.FirstOrDefault(begivenhed => begivenhed.begivenhed_ID == id);
    }

    public List<Medlem> FindBegivenhedsDeltager(int begivenhedsID)
    {
        return bookings
            .Where(b => b.begivenheder.begivenhed_ID == begivenhedsID)
            .Select(b => b.medlem)
            .ToList();
    }

    public void visDeltagere(int begivenhedID)
    {
        var deltagere = FindBegivenhedsDeltager(begivenhedID);
        Console.WriteLine(deltagere.Count());

        foreach (var deltager in deltagere)
        {
            Console.WriteLine(deltager.Navn);
        }
    }

}

