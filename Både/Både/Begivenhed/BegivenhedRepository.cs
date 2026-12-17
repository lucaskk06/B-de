using System;
using System.Collections.Generic;
using System.Text;


public class BegivenhedRepository : IBegivenhedRepository
{
    public static List<Begivenhed> begivenheder = new List<Begivenhed>();

    public void Tilføj(Begivenhed b)
    {
        b.begivenhed_ID = LavID();
        tjekID(b.begivenhed_ID);

        begivenheder.Add(b);
    }
    public List<Begivenhed> Visning()
    {
        return begivenheder;
    }

    public void Opdater(int id, string navn, DateTime dato, string lokation, string beskrivelse)
    {

        foreach (Begivenhed b in begivenheder)
        {
            if (b.begivenhed_ID == id)
            {
                b.BegivenhedNavn = navn;
                b.Begivenhed_dato = dato;
                b.Lokation = lokation;
                b.Beskrivelse = beskrivelse;
            }
        }

    }
    public void Slet(int id)
    {
        begivenheder.RemoveAll(b => b.begivenhed_ID == id);
    }

    public void KonverterDato(string input)
    {
        DateTime konverteretDato;

        try
        {
            konverteretDato = Convert.ToDateTime(input);
        }
        catch (FormatException)
        {
            Console.WriteLine("Dato er ikke korrekt format");
        }
    }

    public int LavID()
    {
        return begivenheder.Count == 0
            ? 1
            : begivenheder.Max(x => x.begivenhed_ID) + 1;
    }

    public bool tjekID(int id)
    {
        foreach (Begivenhed b in begivenheder)
        {
            if (b.begivenhed_ID == id)
            {
                return true;
            }
        }

        return false;
    }


}

