using System.Globalization;


public static class MedlemsProgram
{
    // Oprettes kun én gang, så brugere og login bliver husket
    private static AdministratorSystem AdminSystem = new AdministratorSystem();
    private static MedlemsSystem system = new MedlemsSystem();
    private static Opretkonto opretKonto = new Opretkonto(system);
    private static Login login = new Login(system);
    private static Login Alogin = new Login(AdminSystem);

    static MedlemsProgram()
    {
        AdminSystem.TilfoejAdmin("NLK", "Admin123");
        system.TilfoejMedlem("John", "1234");
        system.TilfoejMedlem("Johnny", "12345");
    }

    public static bool MedlemsprogramsKØR()
    {
        Console.WriteLine("velkommen til Hillerød Sejlklub");

        while (true)
        {
            Console.WriteLine("Indtast venligst tallet tilsvarende til det du ønsker at gøre:");
            Console.WriteLine(" ");
            Console.WriteLine("------------------");
            Console.WriteLine("1. Opret konto");
            Console.WriteLine("2. Login på konto");
            Console.WriteLine("3. Afslut program");
            Console.WriteLine("------------------");
            Console.WriteLine(" ");
            Console.Write("Vælg: ");
            string aktionvalg = Console.ReadLine();
            Console.WriteLine(" ");

            switch (aktionvalg)
            {
                case "1":
                    opretKonto.OpretNyKonto();
                    break;

                case "2":
                    // Er man allerede logget ind, går man direkte til sin menu
                    if (login.ErLoggetInd || Alogin.ErLoggetInd)
                    {
                        Login aktivtLogin = login.ErLoggetInd ? login : Alogin;
                        new MenuSystem(system, aktivtLogin).StartMenu();

                        if (aktivtLogin.ErLoggetInd)
                        {
                            return true;
                        }
                        break;
                    }

                    Console.WriteLine("Ønsker du at logge ind på din konto? (Ja/Nej)");
                    string LoginSvar = Console.ReadLine();
                    Console.WriteLine(" ");

                    if (LoginSvar.ToLower() == "ja")
                    {
                        Console.WriteLine("1. Medlemslogin");
                        Console.WriteLine("2. Adminlogin");
                        Console.WriteLine(" ");
                        Console.Write("Vælg: ");
                        string valg = Console.ReadLine();
                        Console.WriteLine(" ");

                        if (valg == "1")
                        {
                            login.LogInd();

                            if (login.ErLoggetInd)
                            {
                                MenuSystem menu = new MenuSystem(system, login);
                                menu.StartMenu();

                                if (login.ErLoggetInd)
                                {
                                    return true; // valgte "Gå til hjemmesiden"
                                }
                            }
                        }
                        else if (valg == "2")
                        {
                            Alogin.LogInd();

                            if (Alogin.ErLoggetInd)
                            {
                                MenuSystem menu = new MenuSystem(system, Alogin);
                                menu.StartMenu();

                                if (Alogin.ErLoggetInd)
                                {
                                    return true;
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Ugyldigt valg!");
                        }
                    }
                    else if (LoginSvar.ToLower() == "nej")
                    {
                        Console.WriteLine("Du har valgt ikke at logge ind");
                    }
                    break;

                case "3":
                    Console.WriteLine("Du har valgt at afslutte programmet");
                    return false;
            }
        }
    }
}