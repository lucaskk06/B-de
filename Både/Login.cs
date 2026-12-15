using System;
using System.Collections.Generic;
using System.Text;

public class Login
{
    private AdministratorSystem Asystem;
    private MedlemsSystem system;

    public bool IsAdmin { get; private set; } = false;
    public bool ErLoggetInd { get; private set; } = false;
    public string Brugernavn { get; private set; }
    public int BrugerID { get; private set; }
    public Login(AdministratorSystem AdministratorSystem)
    {
        Asystem = AdministratorSystem;
    }

    public Login(MedlemsSystem medlemsSystem)
    {
        system = medlemsSystem;
    }

    public void LogInd()
    {
        Console.WriteLine("Indtast dit brugernavn:");
        string navn = Console.ReadLine();

        Console.WriteLine("Indtast din adgangskode:");
        string adgangskode = Console.ReadLine();

        if (system != null)
        {
            Medlem medlem = system.FindMedlem(navn, adgangskode);

            if (medlem != null)
            {
                ErLoggetInd = true;
                IsAdmin = false;
                Brugernavn = navn;
                BrugerID = medlem.ID;

                Console.WriteLine("Du er nu logget ind!");
            }
            else
            {
                Console.WriteLine("Forkert brugernavn eller adgangskode!");
            }
        }
        else if (Asystem != null)
        {
            if (Asystem.KontrollerALogin(navn, adgangskode))
            {
                ErLoggetInd = true;
                IsAdmin = true;
                Brugernavn = navn;

                Console.WriteLine("Du er nu logget ind som administrator!");
            }
            else
            {
                Console.WriteLine("Forkert brugernavn eller adgangskode!");
            }
        }
    }

    public void LogUd()
    {
        ErLoggetInd = false;
        IsAdmin = false;
        Brugernavn = null;
        BrugerID = 0;

        Console.WriteLine("Du er nu logget ud!");
        Console.WriteLine(" ");
    }

}
