using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;


public class BegivenhedUI
{
    BegivenhedService service = new BegivenhedService();
    BegivenhederBookingService begivenhedTilmeldning = new BegivenhederBookingService();

    int valg = 0;

    static DateTime DatoInput()
    {
        DateTime dato;

        while (true)
        {
            string input = Console.ReadLine();

            if (DateTime.TryParseExact(input, "dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out dato))
            {
                dato = Convert.ToDateTime(input);
                return dato;
            }

            Console.WriteLine("Ikke valid dato. Prøv igen. Formattet er: dd-MM-yyyy HH:mm");
        }

    }

    

    public void StartBegivenhedManager()
    {
        service.OpretBegivenhed("Klargøring", new DateTime(2026, 4, 10, 09,30,0), "Hillerød", "Vi mødes lørdag kl 9 til for at gøre klubbens både klar til den nye sæson.");
        service.OpretBegivenhed("standerhejsning", new DateTime(2026, 4, 20, 13, 00, 0), "Hillerød", "Starter den nye sæson godt ud");
        service.OpretBegivenhed("Første klubsejlads", new DateTime(2026, 5, 30, 14, 30, 0), "Hillerød", "Så er vi klar til den nye sæsson");
        service.OpretBegivenhed("bro-optagning", new DateTime(2026, 4, 20, 08, 30, 0),"Hillerød","Vi mødes kl 8:30 til morgenmad og forventer at have standerhejsning kl 13.");
        service.OpretBegivenhed("sommerfrokost", new DateTime(2026, 7, 10, 12, 30, 0), "Hillerød", "Så er vi klar til den nye sæsson");

        while (valg != 5)
        {
            Console.WriteLine("===== Velkommen til Begivenhed Manager =======");
            Console.WriteLine("1. Vis begivenheder");
            Console.WriteLine("2. Tilmeld Begivenhed");

            // Kun Admin
            Console.WriteLine("3. Tilføj Begivenheder");
            Console.WriteLine("4. Opdater begivenheder");
            Console.WriteLine("5. Slet begivenhed");
            Console.WriteLine("6. Luk programmet");

            Console.WriteLine("Valg et tal");

            if (!int.TryParse(Console.ReadLine(), out valg))
            {
                Console.WriteLine("Ugyldigt valg");
                continue;
            }

            switch (valg)
            {
                case 1:
                    foreach (Begivenhed be in service.Visning())
                    {
                        Console.WriteLine(
                            $"{be.begivenhed_ID} {be.BegivenhedNavn} {be.Begivenhed_dato} {be.Lokation} {be.Beskrivelse}");
                    }
                    break;

                case 2:
                    foreach (Begivenhed be in service.VisKommendeBegivenheder())
                    {
                        Console.WriteLine(
                            $"{be.begivenhed_ID} {be.BegivenhedNavn} {be.Begivenhed_dato} {be.Lokation} {be.Beskrivelse}");
                    }
                    Console.WriteLine("For at tilmelde en begivenhed skal du angive begivenhedens ID");
                    int tilmeldningInput = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Angiv sit medlems ID, navn og password for at kunne tilmelde dig");
                    int medlemsID = Convert.ToInt32(Console.ReadLine);
                    string navn = Console.ReadLine();
                    string adgangskode = Console.ReadLine();

                    Medlem medlem = new Medlem(navn, medlemsID, adgangskode);

                    try
                    {
                        begivenhedTilmeldning.tilmeldning(medlem,tilmeldningInput);
                    }
                    catch(NullReferenceException)
                    {
                        Console.WriteLine("Ugyldigt begivenheds ID.");
                    }

                    Console.WriteLine("Begivenhed tilmeldt");
                    break;

                case 3:
                    Begivenhed b = new Begivenhed();

                    Console.WriteLine("Indtast oplysning til din begivenhed");

                    Console.WriteLine("Navn: ");
                    b.BegivenhedNavn = Console.ReadLine();

                    Console.WriteLine("Indtast begivenhedsdato (dd-MM-yyyy HH:mm): ");
                    b.Begivenhed_dato = DatoInput();

                    Console.WriteLine("Lokation: ");
                    b.Lokation = Console.ReadLine();

                    Console.WriteLine("Angiv beskrivelse for begivenhed");
                    b.Beskrivelse = Console.ReadLine();

                    service.Tilføj(b);
                    Console.WriteLine($"{b.BegivenhedNavn} er tilføjet til begivenheder");
                    break;

                case 4:
                    Console.WriteLine("Begivenhed ID: ");

                    if (!int.TryParse(Console.ReadLine(), out int id))
                    {
                        Console.WriteLine("Ugyldigt ID");
                        break;
                    }

                    Console.WriteLine("Nyt navn");
                    string navnB = Console.ReadLine();

                    Console.WriteLine("Ny dato: ");
                    DateTime nyDato = DatoInput();

                    Console.WriteLine("Ny Lokation");
                    string lokation = Console.ReadLine();

                    Console.WriteLine("Ny beskrivelse");
                    string beskrivelse = Console.ReadLine();

                    service.Opdater(id, navnB, nyDato, lokation, beskrivelse);
                    break;

                case 5:
                    Console.WriteLine("Begivenheds ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int slettetID))
                    {
                        Console.WriteLine("Ugyldigt ID");
                    }

                    service.Slet(slettetID);
                    Console.WriteLine("Begivenhed slettet.");
                    break;

                case 6:
                    Console.WriteLine("Begivenhed manager lukkes ned");
                    break;

                default:
                    Console.WriteLine("Ugyldigt valg");
                    break;
            }
        }
    }

}

