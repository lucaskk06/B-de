using System;
using System.Collections.Generic;
using System.Text;

public class Medlem
{
    public string Navn { get; set; }
    public int ID { get; set; }
    public string Adgangskode { get; set; }

    public Medlem(string navn, int id, string adgangskode)
    {
        Navn = navn;
        ID = id;
        Adgangskode = adgangskode;
    }
}
