using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eletmodprofil
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Életmód és Étrend Kalkulátor - Adatbekérés ===\n");

            char nem = BekerKarakter("Nem (F - Férfi, N - Nő): ", new[] { 'F', 'N' });

            int eletkor = BekerEgesz("Életkor (14 - 100 év): ", 14, 100);

            int magassag = BekerEgesz("Testmagasság (cm): ", 100, 250);

            double jelenlegiSuly = BekerTort("Jelenlegi testsúly (kg): ", 30.0, 300.0);

            Console.WriteLine("\nAktivitási szint:");
            Console.WriteLine("1 - Ülőmunka, minimális mozgás");
            Console.WriteLine("2 - Enyhén aktív – heti 1–2 edzés");
            Console.WriteLine("3 - Mérsékelten aktív – heti 3–4 edzés");
            Console.WriteLine("4 - Nagyon aktív – heti 5–6 edzés");
            Console.WriteLine("5 - Extrém aktív – fizikai munka vagy napi 2 edzés");
            int aktivitasValasztas = BekerEgesz("Válassz (1-5): ", 1, 5);

            double[] szorzok = { 1.2, 1.375, 1.55, 1.725, 1.9 };
            double aktivitasSzorzo = szorzok[aktivitasValasztas - 1];

            Console.WriteLine("\nFő cél:");
            Console.WriteLine("1 - Fogyás");
            Console.WriteLine("2 - Súlytartás");
            Console.WriteLine("3 - Izomtömeg-növelés");
            int foCel = BekerEgesz("Válassz (1-3): ", 1, 3);

            double? celSuly = null;
            if (foCel == 1)
            {
                celSuly = BekerTort($"Céltestsúly (kg, kisebb mint {jelenlegiSuly} kg): ", 30.0, jelenlegiSuly - 0.1);
            }
            else if (foCel == 3)
            {
                celSuly = BekerTort($"Céltestsúly (kg, nagyobb mint {jelenlegiSuly} kg): ", jelenlegiSuly + 0.1, 300.0);
            }

            Console.WriteLine("\nÉtrendi preferencia:");
            Console.WriteLine("1 - Kiegyensúlyozott");
            Console.WriteLine("2 - Alacsony szénhidrátos / Low-carb");
            Console.WriteLine("3 - Sportolói / Magas fehérjetartalmú");
            int etrend = BekerEgesz("Válassz (1-3): ", 1, 3);

            int kave = BekerEgesz("\nNapi kávéfogyasztás (csésze, min. 0): ", 0, 20);

            double alvas = BekerTort("Átlagos napi alvásidő (óra): ", 0.0, 24.0);

            char dohanyzikChar = BekerKarakter("Dohányzik-e? (I/N): ", new[] { 'I', 'N' });
            bool dohanyzik = (dohanyzikChar == 'I');

            double magassagMeterben = magassag / 100.0;
            double bmi = Math.Round(jelenlegiSuly / (magassagMeterben * magassagMeterben), 2);

            string bmiKategoria;
            if (bmi < 18.5)
            {
                bmiKategoria = "Sovány";
            }
            else if (bmi < 25.0)
            {
                bmiKategoria = "Normál";
            }
            else if (bmi < 30.0)
            {
                bmiKategoria = "Túlsúlyos";
            }
            else
            {
                bmiKategoria = "Elhízott";
            }

            double bmr;
            if (nem == 'F')
            {
                bmr = (10 * jelenlegiSuly) + (6.25 * magassag) - (5 * eletkor) + 5;
            }
            else
            {
                bmr = (10 * jelenlegiSuly) + (6.25 * magassag) - (5 * eletkor) - 161;
            }
            bmr = Math.Round(bmr, 2);

            double tdee = Math.Round(bmr * aktivitasSzorzo, 2);
            double celKaloria = tdee;
            bool minimumKorlatAktivalva = false;

            if (foCel == 1)
            {
                celKaloria = tdee - 500;
                double minimumKaloria = (nem == 'F') ? 1500.0 : 1200.0;

                if (celKaloria < minimumKaloria)
                {
                    celKaloria = minimumKaloria;
                    minimumKorlatAktivalva = true;
                }
            }
            else if (foCel == 3)
            {
                celKaloria = tdee + 350;
            }
            celKaloria = Math.Round(celKaloria, 2);

            double feherjeArany, szenhidratArany, zsirArany;
            if (etrend == 1)
            {
                feherjeArany = 0.20;
                szenhidratArany = 0.50;
                zsirArany = 0.30;
            }
            else if (etrend == 2)
            {
                feherjeArany = 0.30;
                szenhidratArany = 0.20;
                zsirArany = 0.50;
            }
            else
            {
                feherjeArany = 0.35;
                szenhidratArany = 0.45;
                zsirArany = 0.20;
            }

            double feherjeGramm = Math.Round((celKaloria * feherjeArany) / 4.0, 1);
            double szenhidratGramm = Math.Round((celKaloria * szenhidratArany) / 4.0, 1);
            double zsirGramm = Math.Round((celKaloria * zsirArany) / 9.0, 1);

            double folyadekIgeny = jelenlegiSuly * 0.035;
            if (aktivitasValasztas == 4 || aktivitasValasztas == 5)
            {
                folyadekIgeny += 0.5;
            }
            folyadekIgeny += kave * 0.2;
            folyadekIgeny = Math.Round(folyadekIgeny, 2);
            double? becsultHetek = null;

            if (foCel != 2 && celSuly.HasValue)
            {
                double sulyKulonbseg = Math.Abs(jelenlegiSuly - celSuly.Value);
                double osszesKaloriaElteres = sulyKulonbseg * 7700.0;
                double napiTenylegesElteres = Math.Abs(tdee - celKaloria);

                if (napiTenylegesElteres > 0)
                {
                    double szuksegesNapok = osszesKaloriaElteres / napiTenylegesElteres;
                    becsultHetek = Math.Round(szuksegesNapok / 7.0, 1);
                }
            }


            Console.WriteLine("\n--- RÖGZÍTETT ADATOK ÉS EREDMÉNYEK ---");
            Console.WriteLine($"Nem: {(nem == 'F' ? "Férfi" : "Nő")}");
            Console.WriteLine($"Életkor: {eletkor} év | Magasság: {magassag} cm | Jelenlegi súly: {jelenlegiSuly} kg");
            Console.WriteLine($"Aktivitási szorzo: {aktivitasSzorzo}");
            Console.WriteLine($"Cél: {(foCel == 1 ? "Fogyás" : foCel == 2 ? "Súlytartás" : "Izomtömeg-növelés")}");
            if (celSuly.HasValue) Console.WriteLine($"Céltestsúly: {celSuly.Value} kg");
            Console.WriteLine($"Étrend típusa: {etrend}. opció");
            Console.WriteLine($"Kávé: {kave} csésze/nap | Alvás: {alvas} óra/nap | Dohányzik: {(dohanyzik ? "Igen" : "Nem")}");
            Console.WriteLine($"Testtömegindex (BMI): {bmi} ({bmiKategoria})");
            Console.WriteLine($"Alapanyagcsere (BMR): {bmr} kcal/nap");
            Console.WriteLine($"Napi teljes energiaigény (TDEE): {tdee} kcal/nap");
            Console.WriteLine($"Ajánlott napi célkalória: {celKaloria} kcal/nap");

            if (minimumKorlatAktivalva)
            {
                Console.WriteLine($"FIGYELEM: A számított kalóriaérték az egészségügyi minimum alá esett volna, ezért a program automatikusan {celKaloria} kcal/nap értékre állította be!");
            }
            if (foCel != 2 && celSuly.HasValue)
            {
                if (becsultHetek.HasValue)
                {
                    Console.WriteLine($"A céltestsúly eléréséhez szükséges becsült idő: {becsultHetek.Value} hét");
                }
                else
                {
                    Console.WriteLine("A biztonsági kalóriakorlát miatt nincs kalóriadeficit, így az időtartam nem számítható ki.");
                }
            }


            Console.WriteLine($"Ajánlott napi folyadékbevitel: {folyadekIgeny} liter/nap");

            Console.WriteLine("\n--- NAPI MAKROTÁPANYAG-SZÜKSÉGLET ---");
            Console.WriteLine($"Fehérje ({feherjeArany * 100}%): {feherjeGramm} g");
            Console.WriteLine($"Szénhidrát ({szenhidratArany * 100}%): {szenhidratGramm} g");
            Console.WriteLine($"Zsír ({zsirArany * 100}%): {zsirGramm} g");

            Console.ReadKey();
        }

        static char BekerKarakter(string uzenet, char[] ervenyesKarakterek)
        {
            while (true)
            {
                Console.Write(uzenet);
                string bemenet = Console.ReadLine()?.Trim().ToUpper();
                if (!string.IsNullOrEmpty(bemenet) && bemenet.Length == 1 && Array.Exists(ervenyesKarakterek, c => c == bemenet[0]))
                {
                    return bemenet[0];
                }
                Console.WriteLine("Hibás bevitel! Próbáld újra.");
            }
        }

        static int BekerEgesz(string uzenet, int min, int max)
        {
            while (true)
            {
                Console.Write(uzenet);
                if (int.TryParse(Console.ReadLine(), out int ertek) && ertek >= min && ertek <= max)
                {
                    return ertek;
                }
                Console.WriteLine($"Hibás bevitel! Adj meg egy egész számot {min} és {max} között.");
            }
        }

        static double BekerTort(string uzenet, double min, double max)
        {
            while (true)
            {
                Console.Write(uzenet);
                string bemenet = Console.ReadLine()?.Replace(',', '.');
                if (double.TryParse(bemenet, out double ertek) && ertek >= min && ertek <= max)
                {
                    return ertek;
                }
                Console.WriteLine($"Hibás bevitel! Adj meg egy számot {min} és {max} között.");
            }
        }
    }
}
