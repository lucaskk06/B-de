using System.Globalization;
AdministratorSystem AdminSystem = new AdministratorSystem();

AdminSystem.TilfoejAdmin("NLK", "Admin123");

MedlemsSystem system = new MedlemsSystem();

system.TilfoejMedlem("John", "1234");
system.TilfoejMedlem("Johnny", "12345");

Opretkonto opretKonto = new Opretkonto(system);

Login login = new Login(system);
Login Alogin = new Login(AdminSystem);

    Console.WriteLine("velkommen til Hillerød Sejlklub");

bool Aktiv = true;
while (Aktiv)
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
                    }
                }
                else if (valg == "2")
                {
                    Alogin.LogInd();

                    if (Alogin.ErLoggetInd)
                    {
                        MenuSystem menu = new MenuSystem(system, Alogin);
                        menu.StartMenu();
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
            Aktiv = false;
            break;
    }
}