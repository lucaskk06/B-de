using System;
using System.Collections.Generic;
using System.Text;


public class BegivenhedService
{
    BegivenhedRepository repo = new BegivenhedRepository();

    public void Tilføj(Begivenhed b)
    {
        repo.Tilføj(b);
    }
    public List<Begivenhed> Visning()
    {
        return repo.Visning();
    }

    public void OpretBegivenhed(string navn, DateTime dato, string lokation, string beskrivelse)
    {
        Begivenhed b = new Begivenhed();
        repo.LavID();
        b.BegivenhedNavn = navn;
        b.Begivenhed_dato = dato;
        b.Lokation = lokation;
        b.Beskrivelse = beskrivelse;
        repo.Tilføj(b);
    }

    public void Opdater(int id, string navn, DateTime dato, string lokation, string beskrivelse)
    {
        repo.Opdater(id, navn, dato, lokation, beskrivelse);
    }
    public void Slet(int id)
    {
        repo.Slet(id);
    }

    public List<Begivenhed> VisAlleKronologisk()
    {
        return repo.Visning()
            .OrderBy(b => b.Begivenhed_dato)
            .ToList();
    }

    public List<Begivenhed> VisKommendeBegivenheder()
    {
        return repo.Visning()
            .Where(b => b.Begivenhed_dato >= DateTime.Now)
            .OrderBy(e => e.Begivenhed_dato)
            .ToList();
    }

    

}

