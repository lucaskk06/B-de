using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

public class MedlemsSystem
{
    private List<Medlem> medlemmer = new List<Medlem>();

    private int næsteID = 1;

    public int TilfoejMedlem(string navn, string adgangskode)
    {
        // Opret medlem med automatisk ID
        Medlem nytMedlem = new Medlem(navn, næsteID, adgangskode);

        medlemmer.Add(nytMedlem);

        int oprettetID = næsteID;

        // Gør klar til næste medlem
        næsteID++;

        return oprettetID;

    }

    public void VisMedlemmer(Login login)
    {
        if (login.ErLoggetInd && login.IsAdmin)
        {
            foreach (Medlem medlem in medlemmer)
            {
                Console.WriteLine("------------------");
                Console.WriteLine("Navn: " + medlem.Navn);
                Console.WriteLine("ID: " + medlem.ID);
                Console.WriteLine("Adgangskode: " + medlem.Adgangskode);
            }
        }
        else
        {
            Console.WriteLine("Du har ikke adgang til denne kommando!");
        }
    }


    public void VisMedlem(int id)
    {
        Medlem medlem = medlemmer.Find(m => m.ID == id);

        if (medlem != null)
        {
            Console.WriteLine(" ");
            Console.WriteLine("------------------");
            Console.WriteLine("Navn: " + medlem.Navn);
            Console.WriteLine("ID: " + medlem.ID);
            Console.WriteLine("Adgangskode: " + medlem.Adgangskode);
            Console.WriteLine("------------------");
            Console.WriteLine(" ");
        }
        else
        {
            Console.WriteLine("Medlemmet blev ikke fundet!");
        }
    }

    public bool KontrollerLogin(string navn, string adgangskode)
    {
        Medlem medlem = medlemmer.Find(m =>
            m.Navn == navn && m.Adgangskode == adgangskode);

        if (medlem != null)
        {
            return true;
        }

        return false;
    }

    public Medlem FindMedlem(string navn, string adgangskode)
    {
        return medlemmer.Find(m =>
            m.Navn == navn && m.Adgangskode == adgangskode);
    }

    public bool SletMedlem(int id)
    {
        Medlem medlem = medlemmer.Find(m => m.ID == id);

        if (medlem != null)
        {
            medlemmer.Remove(medlem);
            return true;
        }

        return false;
    }
}