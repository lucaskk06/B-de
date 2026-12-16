using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;


internal class BegivenhedUI
{
    BegivenhedService service = new BegivenhedService();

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

            Console.WriteLine("Ikke valid dato. Prøv igen");
        }

    }

    public void StartProgram()
    {
        while (valg != 5)
        {
            Console.WriteLine("===== Begivenhed Manager =======");
            Console.WriteLine("1. Tilføj Event");
            Console.WriteLine("2. Vis begivenheder");
            Console.WriteLine("3. Opdater begivenheder");
            Console.WriteLine("4. Slet begivenhed");
            Console.WriteLine("5. Luk programmet");

            Console.WriteLine("Valg et tal");

            if (!int.TryParse(Console.ReadLine(), out valg))
            {
                Console.WriteLine("Ugyldigt valg");
                continue;
            }

            switch (valg)
            {
                case 1:
                    Begivenhed b = new Begivenhed();

                    Console.WriteLine("Indtast oplysning til din begivenhed");

                    Console.WriteLine("ID: ");

                    if (int.TryParse(Console.ReadLine(), out b.begivenhed_ID))
                    {
                        Console.WriteLine("Ugyldigt ID");
                        break;
                    }
                    Console.WriteLine("Navn: ");
                    b.BegivenhedNavn = Console.ReadLine();

                    Console.WriteLine("Indtast begivenhedsdato (dd-MM-yyyy HH:mm): ");
                    b.Begivenhed_dato = DatoInput();

                    Console.WriteLine("Lokation: ");
                    b.Lokation = Console.ReadLine();

                    service.Tilføj(b);
                    Console.WriteLine($"{b.BegivenhedNavn} er tilføjet til begivenheder");
                    break;

                case 2:
                    foreach (Begivenhed be in service.Visning())
                    {
                        Console.WriteLine(
                            $"{be.begivenhed_ID} {be.BegivenhedNavn} {be.Begivenhed_dato} {be.Lokation}");
                    }
                    break;


                case 3:
                    Console.WriteLine("Begivenhed ID: ");

                    if (!int.TryParse(Console.ReadLine(), out int id))
                    {
                        Console.WriteLine("Ugyldigt ID");
                        break;
                    }

                    Console.WriteLine("Nyt navn");
                    string navn = Console.ReadLine();

                    Console.WriteLine("Ny dato: ");
                    DateTime nyDato = DatoInput();

                    Console.WriteLine("Ny Lokation");
                    string lokation = Console.ReadLine();

                    service.Opdater(id, navn, nyDato, lokation);
                    break;

                case 4:
                    Console.WriteLine("Begivenheds ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int slettetID))
                    {
                        Console.WriteLine("Ugyldigt ID");
                    }

                    service.Slet(slettetID);
                    Console.WriteLine("Begivenhed slettet.");
                    break;

                case 5:
                    Console.WriteLine("Begivenhed manager lukkes ned");
                    break;

                default:
                    Console.WriteLine("Ugyldigt valg");
                    break;
            }
        }
    }

}

