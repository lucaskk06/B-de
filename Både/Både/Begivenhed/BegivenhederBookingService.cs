using System;
using System.Collections.Generic;
using System.Text;


public class BegivenhederBookingService
{

    private readonly BegivenhedRepository repo = new BegivenhedRepository();
    public List<BegivenhedBooking> bookings = new();

    public void tilføjBegivenhed(Begivenhed nyBegivenhed)
    {
        repo.Tilføj(nyBegivenhed);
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
            medlem = medlem,
            begivenheder = begivenhed
        });

        return true;
    }

    public Begivenhed GetByID(int id)
    {
        return repo.Visning()
            .FirstOrDefault(b => b.begivenhed_ID == id);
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

