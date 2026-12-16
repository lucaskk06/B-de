using System;
using System.Collections.Generic;
using System.Text;


using System;

public class MenuSystem
{
    private MedlemsSystem system;
    private Login login;
    public MenuSystem(MedlemsSystem medlemsSystem, Login brugerLogin)
    {
        system = medlemsSystem;
        login = brugerLogin;
    }

    public void StartMenu()
    {
        if (!login.ErLoggetInd)
        {
            Console.WriteLine("Du skal logge ind først!");
            return;
        }

        if (login.IsAdmin)
        {
            AdminMenu();
        }
        else
        {
            MedlemsMenu();
        }
    }

    private void AdminMenu()
    {
        bool aktiv = true;

        while (aktiv)
        {
            Console.WriteLine(" ");
            Console.WriteLine("\n--- ADMINISTRATORMENU ---");
            Console.WriteLine("1. Se alle medlemmer");
            Console.WriteLine("2. Se et bestemt medlem");
            Console.WriteLine("3. Slet medlem");
            Console.WriteLine("4. Log ud");
            Console.WriteLine("5. Gå til hjemmesiden");

            Console.Write("Vælg: ");
            string valg = Console.ReadLine();

            switch (valg)
            {
                case "1":
                    Console.WriteLine(" ");
                    system.VisMedlemmer(login);
                    Console.WriteLine(" ");
                    break;

                case "2":
                    Console.WriteLine(" ");
                    Console.Write("Indtast medlems-ID: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                        system.VisMedlem(id);
                    else
                        Console.WriteLine("Ugyldigt ID!");
                    Console.WriteLine(" ");
                    break;

                case "3":
                    Console.Write("Indtast medlems-ID: ");
                    if (int.TryParse(Console.ReadLine(), out int sletID))
                    {
                        if (system.SletMedlem(sletID))
                            Console.WriteLine("Medlem slettet!");
                        else
                            Console.WriteLine("Medlem blev ikke fundet!");
                    }
                    else
                        Console.WriteLine("Ugyldigt ID!");
                    break;

                case "4":
                    login.LogUd();
                    aktiv = false;
                    break;

                case "5":
                    aktiv = false;
                    break;


                default:
                    Console.WriteLine("Ugyldigt valg!");
                    break;
            }
            Console.WriteLine();
        }
    }

    private void MedlemsMenu()
    {
        bool aktiv = true;

        while (aktiv)
        {
            Console.WriteLine(" ");
            Console.WriteLine("\n--- MEDLEMSMENU ---");
            Console.WriteLine("1. Se egne oplysninger");
            Console.WriteLine("2. Log ud");
            Console.WriteLine("3. Gå til hjemmesiden");

            Console.Write("Vælg: ");
            string valg = Console.ReadLine();

            switch (valg)
            {
                case "1":
                    system.VisMedlem(login.BrugerID);
                    break;

                case "2":
                    login.LogUd();
                    aktiv = false;
                    break;

                case "3":
                    aktiv = false; 
                    break;

                default:
                    Console.WriteLine("Ugyldigt valg!");
                    break;
            }
            Console.WriteLine();
        }
    }
}
