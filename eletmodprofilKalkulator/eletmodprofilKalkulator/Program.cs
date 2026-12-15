using System;

namespace eletmodprofilKalkulator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Életmódprofil kalkulátor");
            char nem = BekerNem();
            int kor = BekerEgesz("Életkor (14-100 év): ", 14, 100);
            int magassag = BekerEgesz("Testmagasság (100-250 cm): ", 100, 250);
            double suly = BekerTort("Jelenlegi testsúly (30-300 kg): ", 30, 300);

            Console.WriteLine("\nAktivitás: 1-Ülő, 2-Enyhe, 3-Mérsékelt, 4-Nagyon aktív, 5-Extrém");
            int aktivitas = BekerEgesz("Aktivitási szint (1-5): ", 1, 5);

            Console.WriteLine("\nCél: 1-Fogyás, 2-Súlytartás, 3-Tömegnövelés");
            int cel = BekerEgesz("Fő cél (1-3): ", 1, 3);

            double celSuly = suly;
            if (cel == 1)
            {
                celSuly = BekerTort("Céltestsúly (kisebb legyen): ", 30, suly - 0.1);
            }
            else if (cel == 3)
            {
                celSuly = BekerTort("Céltestsúly (nagyobb legyen): ", suly + 0.1, 300);
            }

            Console.WriteLine("\nÉtrend: 1-Kiegyensúlyozott, 2-Low-carb, 3-Sportolói");
            int etrend = BekerEgesz("Étrendi preferencia (1-3): ", 1, 3);

            int kave = BekerEgesz("Napi kávéfogyasztás (csésze): ", 0, 20);
            double alvas = BekerTort("Átlagos napi alvásidő (óra): ", 0, 24);
            bool dohanyzik = BekerIgenNem("Dohányzik-e? (I/N): ");

            // 2. Számítások
            double bmi = SzamolBMI(suly, magassag);
            double bmr = SzamolBMR(nem, suly, magassag, kor);
            double tdee = bmr * AktivitasSzorzo(aktivitas);

            bool voltKorlat = false;
            double celKaloria = SzamolCelKaloria(tdee, cel, nem, ref voltKorlat);

            double feherje = 0;
            double szenhidrat = 0;
            double zsir = 0;
            SzamolMakrok(celKaloria, etrend, ref feherje, ref szenhidrat, ref zsir);

            double folyadek = SzamolFolyadek(suly, aktivitas, kave);
            double hetek = SzamolHetek(suly, celSuly, tdee, celKaloria);

            // 3. Kiírás
            Console.WriteLine("\nAlapadatok");
            Console.WriteLine("BMI: " + Math.Round(bmi, 1) + " (" + BmiSzoveg(bmi) + ")");
            Console.WriteLine("BMR (alapanyagcsere): " + Math.Round(bmr) + " kcal");
            Console.WriteLine("TDEE (napi energiaigény): " + Math.Round(tdee) + " kcal");

            Console.WriteLine("\nNapi ajánlott bevitel");
            Console.WriteLine("Célkalória: " + Math.Round(celKaloria) + " kcal");
            if (voltKorlat)
            {
                Console.WriteLine("Figyelem: Egészségügyi okokból a napi kalória a minimumra lett állítva!");
            }
            Console.WriteLine("Fehérje: " + Math.Round(feherje) + " g");
            Console.WriteLine("Szénhidrát: " + Math.Round(szenhidrat) + " g");
            Console.WriteLine("Zsír: " + Math.Round(zsir) + " g");
            Console.WriteLine("Folyadékigény: " + Math.Round(folyadek, 1) + " liter");

            if (cel != 2)
            {
                Console.WriteLine("\nIdőterv");
                Console.WriteLine("Becsült időtartam: " + Math.Round(hetek, 1) + " hét");
            }

            Console.WriteLine("\nFigyelmeztetések");
            Figyelmeztetesek(bmi, cel, alvas, kave, dohanyzik);

            Console.ReadLine();
        }

        static char BekerNem()
        {
            while (true)
            {
                Console.Write("Nem (F/N): ");
                string szoveg = Console.ReadLine().ToUpper();
                if (szoveg == "F" || szoveg == "N")
                {
                    return szoveg[0];
                }
                Console.WriteLine("Hibás adat!");
            }
        }

        static int BekerEgesz(string szoveg, int min, int max)
        {
            while (true)
            {
                Console.Write(szoveg);
                int szam;
                if (int.TryParse(Console.ReadLine(), out szam) && szam >= min && szam <= max)
                {
                    return szam;
                }
                Console.WriteLine("Hibás szám! " + min + " és " + max + " közötti értéket adj meg.");
            }
        }

        static double BekerTort(string szoveg, double min, double max)
        {
            while (true)
            {
                Console.Write(szoveg);
                double szam;
                if (double.TryParse(Console.ReadLine(), out szam) && szam >= min && szam <= max)
                {
                    return szam;
                }
                Console.WriteLine("Hibás szám! " + min + " és " + max + " közötti értéket adj meg.");
            }
        }

        static bool BekerIgenNem(string szoveg)
        {
            while (true)
            {
                Console.Write(szoveg);
                string valasz = Console.ReadLine().ToUpper();
                if (valasz == "I") return true;
                if (valasz == "N") return false;
                Console.WriteLine("Hibás válasz!");
            }
        }

        // --- SZÁMÍTÓ METÓDUSOK ---

        static double SzamolBMI(double suly, int magassagCm)
        {
            double magassagM = magassagCm / 100.0;
            return suly / (magassagM * magassagM);
        }

        static string BmiSzoveg(double bmi)
        {
            if (bmi < 18.5) return "Sovány";
            if (bmi < 25.0) return "Normál";
            if (bmi < 30.0) return "Túlsúlyos";
            return "Elhízott";
        }

        static double SzamolBMR(char nem, double suly, int magassag, int kor)
        {
            if (nem == 'F')
            {
                return (10 * suly) + (6.25 * magassag) - (5 * kor) + 5;
            }
            else
            {
                return (10 * suly) + (6.25 * magassag) - (5 * kor) - 161;
            }
        }

        static double AktivitasSzorzo(int szint)
        {
            if (szint == 1) return 1.2;
            if (szint == 2) return 1.375;
            if (szint == 3) return 1.55;
            if (szint == 4) return 1.725;
            return 1.9;
        }

        static double SzamolCelKaloria(double tdee, int cel, char nem, ref bool voltKorlat)
        {
            if (cel == 1)
            {
                double eredmeny = tdee - 500;
                if (nem == 'N' && eredmeny < 1200)
                {
                    voltKorlat = true;
                    return 1200;
                }
                if (nem == 'F' && eredmeny < 1500)
                {
                    voltKorlat = true;
                    return 1500;
                }
                return eredmeny;
            }
            else if (cel == 3)
            {
                return tdee + 350;
            }
            return tdee;
        }

        static void SzamolMakrok(double kaloria, int etrend, ref double f, ref double sz, ref double zs)
        {
            if (etrend == 1)
            {
                f = (kaloria * 0.25) / 4;
                sz = (kaloria * 0.50) / 4;
                zs = (kaloria * 0.25) / 9;
            }
            else if (etrend == 2)
            {
                f = (kaloria * 0.30) / 4;
                sz = (kaloria * 0.25) / 4;
                zs = (kaloria * 0.45) / 9;
            }
            else
            {
                f = (kaloria * 0.35) / 4;
                sz = (kaloria * 0.45) / 4;
                zs = (kaloria * 0.20) / 9;
            }
        }

        static double SzamolFolyadek(double suly, int aktivitas, int kave)
        {
            double liter = suly * 0.035;
            if (aktivitas == 4 || aktivitas == 5)
            {
                liter += 0.5;
            }
            liter += kave * 0.2;
            return liter;
        }

        static double SzamolHetek(double suly, double celSuly, double tdee, double celKaloria)
        {
            double elteres = Math.Abs(tdee - celKaloria);
            if (elteres == 0) return 0;

            double szuksegesKaloria = Math.Abs(suly - celSuly) * 7700;
            return (szuksegesKaloria / elteres) / 7;
        }

        static void Figyelmeztetesek(double bmi, int cel, double alvas, int kave, bool dohanyzik)
        {
            if (bmi < 18.5 && cel == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("A sovány BMI mellett a fogyás veszélyes!");
                Console.ResetColor();
            }
            if (alvas < 7)
            {
                Console.WriteLine("Kevés alvás: Napi 7 óra alatt romlik a regeneráció és a hormonháztartás.");
            }
            if (kave > 4)
            {
                Console.WriteLine("Túlzott koffein: Napi 4 csésze felett már megterhelő a szervezetnek.");
            }
            if (dohanyzik)
            {
                Console.WriteLine("Dohányzás: Károsítja a tüdőt és a keringési rendszert.");
            }
        }
    }
}
