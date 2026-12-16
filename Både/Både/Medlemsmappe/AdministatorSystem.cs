using System;
using System.Collections.Generic;
using System.Text;

public class AdministratorSystem
{

    private List<Administrator> Admins = new List<Administrator>();

    private int AnæsteID = 1;

    public int TilfoejAdmin(string navn, string adgangskode)
    {
        // Opret medlem med automatisk ID
        Administrator nyAdmin = new Administrator(navn, AnæsteID, adgangskode);

        Admins.Add(nyAdmin);

        int oprettetID = AnæsteID;

        // Gør klar til næste medlem
        AnæsteID++;

        return oprettetID;

    }
    public bool KontrollerALogin(string navn, string adgangskode)
    {
        Administrator Amedlem = Admins.Find(m =>
            m.Navn == navn && m.Adgangskode == adgangskode);

        if (Amedlem != null)
        {
            return true;
        }

        return false;
    }
}