using System;
using System.Collections.Generic;
using System.Text;


public class BegivenhedService
{
    BegivenhedDataManager b_dal = new BegivenhedDataManager();

    public void Tilføj(Begivenhed b)
    {
        b_dal.Tilføj(b);
    }
    public List<Begivenhed> Visning()
    {
        return b_dal.Visning();
    }

    public void Opdater(int id, string navn, DateTime dato, string lokation)
    {
        b_dal.Opdater(id, navn, dato, lokation);
    }
    public void Slet(int id)
    {
        b_dal.Slet(id);
    }

}

