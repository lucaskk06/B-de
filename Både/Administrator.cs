using System;
using System.Collections.Generic;
using System.Text;

    public class Administrator
{
    public string Navn { get; set; }
    public int ID { get; set; }
    public string Adgangskode { get; set; }

    public Administrator(string navn, int id, string adgangskode)
    {
        Navn = navn;
        ID = id;
        Adgangskode = adgangskode;
    
    }
}
