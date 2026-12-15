using System;
using System.Globalization;

namespace gepjarmuKalkulator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
          
            Console.WriteLine("   ELEKTROMOS VS. BELSŐ ÉGÉSŰ GÉPJÁRMŰ FENNTARTÁSI KÖLTSÉG (TCO) ");

            int futamidoEv = BeolvasEgesz("Tervezett futamidő (év): ", 1, 50);
            int evesFutasteljesitmeny = BeolvasEgesz("Éves futásteljesítmény (km): ", 100, 500000);

            Console.WriteLine("\nVálassza ki a jármű kategóriáját:");
            Console.WriteLine("  1 - Kisautó (EV: 14 kWh/100km | Hagyományos: 6,0 l/100km)");
            Console.WriteLine("  2 - Kompakt/Szedán (EV: 17 kWh/100km | Hagyományos: 7,5 l/100km)");
            Console.WriteLine("  3 - SUV/Terepjáró (EV: 22 kWh/100km | Hagyományos: 9,0 l/100km)");
            int kategoria = BeolvasEgesz("Kategória sorszáma (1-3): ", 1, 3);

            Console.WriteLine("\nVálassza ki a töltési profilt:");
            Console.WriteLine("  1 - Csak otthon (alap lakossági áramár)");
            Console.WriteLine("  2 - Vegyesen (50% otthon, 50% utcai AC +50% felárral)");
            Console.WriteLine("  3 - Csak utcai villámtöltőkön (100% DC +200% felárral)");
            int toltesiProfil = BeolvasEgesz("Töltési profil sorszáma (1-3): ", 1, 3);

            Console.WriteLine();
            bool vanNapelem = BeolvasIgenNem("Rendelkezik az ingatlan napelem rendszerrel? (I/N): ");
            bool kellWallbox = BeolvasIgenNem("Szükséges otthoni fali töltő (Wallbox) kiépítése? (I/N): ");

            Console.WriteLine();
            double uzemanyagAr = BeolvasTort("1 liter üzemanyag aktuális ára (Ft): ", 1, 5000);
            double alapAramAr = BeolvasTort("1 kWh lakossági áram alapára (Ft): ", 1, 2000);

            double evFogyasztas = 0;
            double hagyomanyosFogyasztas = 0;

            switch (kategoria)
            {
                case 1:
                    evFogyasztas = 14.0;
                    hagyomanyosFogyasztas = 6.0;
                    break;
                case 2:
                    evFogyasztas = 17.0;
                    hagyomanyosFogyasztas = 7.5;
                    break;
                case 3:
                    evFogyasztas = 22.0;
                    hagyomanyosFogyasztas = 9.0;
                    break;
            }

            double otthoniAramAr = vanNapelem ? 0.0 : alapAramAr;
            double sulyozottAramAr = 0.0;

            switch (toltesiProfil)
            {
                case 1:
                    sulyozottAramAr = otthoniAramAr;
                    break;
                case 2:
                    double utcaiAcAr = alapAramAr * 1.5;
                    sulyozottAramAr = (0.5 * otthoniAramAr) + (0.5 * utcaiAcAr);
                    break;
                case 3:
                    sulyozottAramAr = alapAramAr * 3.0;
                    break;
            }
            double hagyomanyosKoltseg = (hagyomanyosFogyasztas / 100.0) * evesFutasteljesitmeny * futamidoEv * uzemanyagAr;
            double evEnergiaKoltseg = (evFogyasztas / 100.0) * evesFutasteljesitmeny * futamidoEv * sulyozottAramAr;
            double wallboxKoltseg = kellWallbox ? 350000.0 : 0.0;
            double evOsszesKoltseg = evEnergiaKoltseg + wallboxKoltseg;

            Console.WriteLine($"   ÖSSZESÍTETT KÖLTSÉGEK ({futamidoEv} ÉV / {futamidoEv * evesFutasteljesitmeny:N0} KM ALATT)");
            Console.WriteLine("{0,-45} {1,18:N0} Ft", "Hagyományos autó üzemanyagköltsége:", hagyomanyosKoltseg);
            Console.WriteLine("{0,-45} {1,18:N0} Ft", "Elektromos autó energiaköltsége:", evEnergiaKoltseg);
            Console.WriteLine("{0,-45} {1,18:N0} Ft", "Elektromos autó beruházási felára (Wallbox):", wallboxKoltseg);
            Console.WriteLine("{0,-45} {1,18:N0} Ft", "Elektromos autó ÖSSZESített költsége:", evOsszesKoltseg);

            double kulonbseg = Math.Abs(hagyomanyosKoltseg - evOsszesKoltseg);

            if (evOsszesKoltseg < hagyomanyosKoltseg)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"A megadott szokások mellett az ELEKTROMOS autó fenntartása éri meg jobban.");
                Console.WriteLine($"Megtakarítás a teljes futamidő alatt: {kulonbseg:N0} Ft.");
            }
            else if (hagyomanyosKoltseg < evOsszesKoltseg)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"A megadott szokások mellett a HAGYOMÁNYOS (belső égésű) autó fenntartása éri meg jobban.");
                Console.WriteLine($"Megtakarítás a teljes futamidő alatt: {kulonbseg:N0} Ft.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("A két hajtáslánc fenntartási költsége pontosan megegyezik.");
            }

            Console.ResetColor();
            Console.WriteLine("\nKilépéshez nyomjon meg egy gombot...");
            Console.ReadKey();
        }

        static int BeolvasEgesz(string uzenet, int min, int max)
        {
            int ertek;
            while (true)
            {
                Console.Write(uzenet);
                string bemenet = Console.ReadLine();

                if (int.TryParse(bemenet, out ertek) && ertek >= min && ertek <= max)
                {
                    return ertek;
                }
                Console.WriteLine($"Hibás bevitel! Kérem adjon meg egy egész számot {min} és {max} között.");
            }
        }

        static double BeolvasTort(string uzenet, double min, double max)
        {
            double ertek;
            while (true)
            {
                Console.Write(uzenet);
                string bemenet = Console.ReadLine()?.Replace(',', '.');

                if (double.TryParse(bemenet, NumberStyles.Any, CultureInfo.InvariantCulture, out ertek) && ertek >= min && ertek <= max)
                {
                    return ertek;
                }
                Console.WriteLine($"Hibás bevitel! Kérem adjon meg egy érvényes számot {min} és {max} között.");
            }
        }

        static bool BeolvasIgenNem(string uzenet)
        {
            while (true)
            {
                Console.Write(uzenet);
                string bemenet = Console.ReadLine()?.Trim().ToUpper();

                if (bemenet == "I")
                {
                    return true;
                }
                if (bemenet == "N")
                {
                    return false;
                }
                Console.WriteLine("Hibás bevitel! Kérem 'I' (Igen) vagy 'N' (Nem) betűvel válaszoljon.");
            }
        }
    }
}
