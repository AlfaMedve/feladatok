using System;
using System.Globalization;

namespace Kalkulator
{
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

                if (honap % 12 == 0 && honap < osszesHonap)
                {
                    aktualisBefizetesOsszeg *= (1 + indexalas);
                }
            }

            double bruttoZaroEgyenleg = aktualisEgyenleg;
            double elertBruttoHozam = Math.Max(0, bruttoZaroEgyenleg - osszesBefizetettToke);
            double adoOsszeg = elertBruttoHozam * nyeresegado;
            double nettoZaroEgyenleg = bruttoZaroEgyenleg - adoOsszeg;

            double realErtek = nettoZaroEgyenleg / Math.Pow(1 + inflacio, futamidoEv);

            Console.WriteLine("Eredmenyek:");
            Console.WriteLine();
            Console.WriteLine($"Befizetett tőke összesen: {osszesBefizetettToke:N0} HUF");
            Console.WriteLine($"Elért bruttó hozam:       {elertBruttoHozam:N0} HUF");
            Console.WriteLine($"Bruttó záróegyenleg:     {bruttoZaroEgyenleg:N0} HUF");
            Console.WriteLine($"Nyereségadó ({nyeresegado * 100}%):      {-adoOsszeg:N0} HUF");
            Console.WriteLine($"Nettó záróegyenleg:      {nettoZaroEgyenleg:N0} HUF");
            Console.WriteLine($"Reálérték (mai érték):   {realErtek:N0} HUF");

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
                if (bemenet == "eves" || bemenet == "eves" || bemenet == "e" || bemenet == "é")
                {
                    return false;
                }
                Console.WriteLine("Hiba! Kérjük, azt írja be, hogy 'havi' vagy 'eves'!");
            }
        }
    }
}
