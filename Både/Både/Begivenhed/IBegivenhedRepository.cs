using System;
using System.Collections.Generic;
using System.Text;


public interface IBegivenhedRepository
{
    public void Tilføj(Begivenhed b);
    public List<Begivenhed> Visning();

    public void Opdater(int id, string navn, DateTime dato, string lokation, string beskrivelse);
    public void Slet(int id);
}

