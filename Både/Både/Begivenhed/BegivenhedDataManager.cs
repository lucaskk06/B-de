using System;
using System.Collections.Generic;
using System.Text;


public class BegivenhedDataManager
{
    public static List<Begivenhed> begivenheder = new List<Begivenhed>();

    public void Tilføj(Begivenhed b)
    {
        begivenheder.Add(b);
    }
    public List<Begivenhed> Visning()
    {
        return begivenheder;
    }

    public void Opdater(int id, string navn, DateTime dato, string lokation)
    {
        foreach (Begivenhed b in begivenheder)
        {
            if (b.begivenhed_ID == id)
            {
                b.BegivenhedNavn = navn;
                b.Begivenhed_dato = dato;
                b.Lokation = lokation;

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

}

