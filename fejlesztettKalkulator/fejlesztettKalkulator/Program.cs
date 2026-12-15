using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace fejlesztettKalkulator
{
    // Új osztály az évenkénti statisztika tárolására
    class EvesEredmeny
    {
        public int Ev { get; set; }
        public double BefizetettToke { get; set; }
        public double BruttoEgyenleg { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = new CultureInfo("hu-HU");

            Console.WriteLine("Kérjük, adja meg a következő adatokat!\n");

            double kezdotoke = BeolvasDouble("Kezdőtőke (HUF): ", 0);
            double rendszeresBefizetes = BeolvasDouble("Rendszeres befizetés összege (HUF): ", 0);
            bool haviBefizetes = BeolvasGyakorisag("Befizetés gyakorisága (havi / eves): ");
            double indexalas = BeolvasDouble("Befizetés éves indexálása (%): ", 0) / 100.0;
            int futamidoEv = BeolvasInt("Futamidő (Év): ", 1);
            double evesHozam = BeolvasDouble("Várható éves hozam (%): ", 0) / 100.0;
            bool haviTokesites = BeolvasGyakorisag("Tőkésítés gyakorisága (havi / eves): ");
            double inflacio = BeolvasDouble("Várható átlagos infláció (%): ", 0) / 100.0;
            double nyeresegado = BeolvasDouble("Nyereségadó és szocho (%): ", 0) / 100.0;

            double aktualisEgyenleg = kezdotoke;
            double osszesBefizetettToke = kezdotoke;
            double aktualisBefizetesOsszeg = rendszeresBefizetes;
            double haviKamatLab = Math.Pow(1 + evesHozam, 1.0 / 12.0) - 1;
            int osszesHonap = futamidoEv * 12;

            List<EvesEredmeny> evesBontas = new List<EvesEredmeny>();

            for (int honap = 1; honap <= osszesHonap; honap++)
            {
                if (haviBefizetes)
                {
                    aktualisEgyenleg += aktualisBefizetesOsszeg;
                    osszesBefizetettToke += aktualisBefizetesOsszeg;
                }
                else if (!haviBefizetes && (honap % 12 == 1))
                {
                    aktualisEgyenleg += aktualisBefizetesOsszeg;
                    osszesBefizetettToke += aktualisBefizetesOsszeg;
                }

                if (haviTokesites)
                {
                    double haviKamat = aktualisEgyenleg * haviKamatLab;
                    aktualisEgyenleg += haviKamat;
                }
                else if (!haviTokesites && (honap % 12 == 0))
                {
                    double evesKamat = aktualisEgyenleg * evesHozam;
                    aktualisEgyenleg += evesKamat;
                }
                if (honap % 12 == 0)
                {
                    evesBontas.Add(new EvesEredmeny
                    {
                        Ev = honap / 12,
                        BefizetettToke = osszesBefizetettToke,
                        BruttoEgyenleg = aktualisEgyenleg
                    });

                    if (honap < osszesHonap)
                    {
                        aktualisBefizetesOsszeg *= (1 + indexalas);
                    }
                }
            }

            double bruttoZaroEgyenleg = aktualisEgyenleg;
            double elertBruttoHozam = Math.Max(0, bruttoZaroEgyenleg - osszesBefizetettToke);
            double adoOsszeg = elertBruttoHozam * nyeresegado;
            double nettoZaroEgyenleg = bruttoZaroEgyenleg - adoOsszeg;
            double realErtek = nettoZaroEgyenleg / Math.Pow(1 + inflacio, futamidoEv);

            Console.WriteLine("\nEredmények:\n");
            Console.WriteLine($"Befizetett tőke összesen: {osszesBefizetettToke:N0} HUF");
            Console.WriteLine($"Elért bruttó hozam:       {elertBruttoHozam:N0} HUF");
            Console.WriteLine($"Bruttó záróegyenleg:     {bruttoZaroEgyenleg:N0} HUF");
            Console.WriteLine($"Nyereségadó ({nyeresegado * 100}%):      {-adoOsszeg:N0} HUF");
            Console.WriteLine($"Nettó záróegyenleg:      {nettoZaroEgyenleg:N0} HUF");
            Console.WriteLine($"Reálérték (mai érték):   {realErtek:N0} HUF\n");

            Console.WriteLine("Évenkénti részletes bontás:");
            Console.WriteLine(new string('-', 60));
            foreach (var elem in evesBontas)
            {
                Console.WriteLine($"{elem.Ev,2}. év | Tőke: {elem.BefizetettToke,14:N0} Ft | Egyenleg: {elem.BruttoEgyenleg,14:N0} Ft");
            }
            Console.WriteLine(new string('-', 60) + "\n");

            Console.Write("Szeretné elmenteni a kalkuláció részleteit egy fájlba? (i/n): ");
            string valasz = Console.ReadLine()?.ToLower().Trim();

            if (valasz == "i" || valasz == "igen")
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter("kalkulacio_eredmeny.txt"))
                    {
                        sw.WriteLine("Befektetési kalkuláció");
                        sw.WriteLine($"Kalkuláció dátuma: {DateTime.Now:yyyy.MM.dd. HH:mm:ss}");
                        sw.WriteLine();
                        sw.WriteLine("Bemeneti paraméterek:");
                        sw.WriteLine($"  Kezdőtőke:                     {kezdotoke:N0} HUF");
                        sw.WriteLine($"  Rendszeres befizetés:          {rendszeresBefizetes:N0} HUF");
                        sw.WriteLine($"  Befizetés gyakorisága:         {(haviBefizetes ? "Havi" : "Éves")}");
                        sw.WriteLine($"  Éves indexálás:                {indexalas * 100}%");
                        sw.WriteLine($"  Futamidő:                      {futamidoEv} év");
                        sw.WriteLine($"  Várható éves hozam:            {evesHozam * 100}%");
                        sw.WriteLine($"  Tőkésítés gyakorisága:         {(haviTokesites ? "Havi" : "Éves")}");
                        sw.WriteLine($"  Várható átlagos infláció:      {inflacio * 100}%");
                        sw.WriteLine($"  Nyereségadó és szocho kulcs:   {nyeresegado * 100}%");
                        sw.WriteLine();
                        sw.WriteLine("Összesített végeremény:");
                        sw.WriteLine($"  Befizetett tőke összesen:      {osszesBefizetettToke:N0} HUF");
                        sw.WriteLine($"  Elért bruttó hozam:            {elertBruttoHozam:N0} HUF");
                        sw.WriteLine($"  Bruttó záróegyenleg:           {bruttoZaroEgyenleg:N0} HUF");
                        sw.WriteLine($"  Nyereségadó és szocho teher:   {-adoOsszeg:N0} HUF");
                        sw.WriteLine($"  Nettó záróegyenleg:            {nettoZaroEgyenleg:N0} HUF");
                        sw.WriteLine($"  Reálérték (mai áron):          {realErtek:N0} HUF");
                        sw.WriteLine();
                        sw.WriteLine("Évenkénti bontás:");
                        sw.WriteLine(new string('-', 60));
                        foreach (var elem in evesBontas)
                        {
                            sw.WriteLine($"{elem.Ev,2}. év | Tőke: {elem.BefizetettToke,14:N0} Ft | Egyenleg: {elem.BruttoEgyenleg,14:N0} Ft");
                        }
                        sw.WriteLine(new string('-', 60));
                    }
                    Console.WriteLine("\nA sikeres mentés megtörtént a 'kalkulacio_eredmeny.txt' fájlba!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nHiba történt a fájl mentése során: {ex.Message}");
                }
            }

            Console.WriteLine("\nA kilépéshez nyomjon meg egy gombot...");
            Console.ReadKey();
        }

        static double BeolvasDouble(string szoveg, double minimum)
        {
            double ertek;
            while (true)
            {
                Console.Write(szoveg);
                string bemenet = Console.ReadLine()?.Replace(" ", "").Replace(",", ".").Trim();
                if (double.TryParse(bemenet, NumberStyles.Any, CultureInfo.InvariantCulture, out ertek) && ertek >= minimum)
                {
                    return ertek;
                }
                Console.WriteLine($"Hiba! Kérjük, egy {minimum}-nál/nél nem kisebb számot adjon meg!");
            }
        }

        static int BeolvasInt(string szoveg, int minimum)
        {
            int ertek;
            while (true)
            {
                Console.Write(szoveg);
                if (int.TryParse(Console.ReadLine(), out ertek) && ertek >= minimum)
                {
                    return ertek;
                }
                Console.WriteLine($"Hiba! Kérjük, egy egész számot adjon meg (min. {minimum})!");
            }
        }

        static bool BeolvasGyakorisag(string szoveg)
        {
            while (true)
            {
                Console.Write(szoveg);
                string bemenet = Console.ReadLine()?.ToLower().Trim();
                if (bemenet == "havi" || bemenet == "h")
                {
                    return true;
                }
                if (bemenet == "eves" || bemenet == "éves" || bemenet == "e" || bemenet == "é")
                {
                    return false;
                }
                Console.WriteLine("Hiba! Kérjük, azt írja be, hogy 'havi' vagy 'eves'!");
            }
        }
    }
}
