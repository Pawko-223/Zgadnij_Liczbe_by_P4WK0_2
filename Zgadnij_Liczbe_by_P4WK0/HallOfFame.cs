using System;
using System.Collections.Generic;

namespace Zgadnij_Liczbe_by_P4WK0
{
    class HallOfFame
    {
        private List<Wynik> wynikiLatwy = new List<Wynik>();
        private List<Wynik> wynikiSredni = new List<Wynik>();
        private List<Wynik> wynikiTrudny = new List<Wynik>();

        public void DodajWynik(int poziom, Wynik nowyWynik)
        {
            if (poziom == 1) wynikiLatwy.Add(nowyWynik);
            else if (poziom == 2) wynikiSredni.Add(nowyWynik);
            else if (poziom == 3) wynikiTrudny.Add(nowyWynik);
        }

        public void WyczyscWszystko()
        {
            wynikiLatwy.Clear();
            wynikiSredni.Clear();
            wynikiTrudny.Clear();
        }

        public bool CzySaJakiesWyniki()
        {
            return wynikiLatwy.Count > 0 || wynikiSredni.Count > 0 || wynikiTrudny.Count > 0;
        }

        public void PokazEkranWynikow(string jezyk)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=========== HALL OF FAME ===========");
                Console.WriteLine(jezyk == "PL" ? "1. Poziom Latwy" : "1. Easy Level");
                Console.WriteLine(jezyk == "PL" ? "2. Poziom Sredni" : "2. Medium Level");
                Console.WriteLine(jezyk == "PL" ? "3. Poziom Trudny" : "3. Hard Level");
                Console.WriteLine(jezyk == "PL" ? "4. Powrot do menu glownego" : "4. Return to main menu");
                Console.WriteLine("====================================");
                Console.Write(jezyk == "PL" ? "Wybierz opcje (1-4): " : "Choose an option (1-4): ");

                string wybor = Console.ReadLine();

                if (wybor == "4") return;
                else if (wybor == "1") WyswietlDlaListy(jezyk == "PL" ? "LATWY" : "EASY", wynikiLatwy, jezyk);
                else if (wybor == "2") WyswietlDlaListy(jezyk == "PL" ? "SREDNI" : "MEDIUM", wynikiSredni, jezyk);
                else if (wybor == "3") WyswietlDlaListy(jezyk == "PL" ? "TRUDNY" : "HARD", wynikiTrudny, jezyk);
                else
                {
                    Console.WriteLine(jezyk == "PL" ? "\nNiepoprawny wybor! Wcisnij Enter." : "\nInvalid choice! Press Enter.");
                    Console.ReadLine();
                }
            }
        }

        private void WyswietlDlaListy(string nazwaPoziomu, List<Wynik> lista, string jezyk)
        {
            Console.Clear();
            Console.WriteLine($"--- TOP 5: {nazwaPoziomu} ---");

            if (lista.Count == 0)
            {
                Console.WriteLine(jezyk == "PL" ? "Brak wynikow w tej kategorii." : "No records in this category.");
            }
            else
            {
                List<Wynik> kopia = new List<Wynik>(lista);
                kopia.Sort();

                int limit = Math.Min(kopia.Count, 5);

                for (int i = 0; i < limit; i++)
                {
                    Wynik w = kopia[i];
                    string znacznikNGPlus = "";
                    if (w.CzyNowaGraPlus)
                    {
                        znacznikNGPlus = jezyk == "PL" ? " [*NOWA GRA PLUS*]" : " [*NEW GAME PLUS*]";
                    }

                    string probText = jezyk == "PL" ? "Prob" : "Tries";
                    string czasText = jezyk == "PL" ? "Czas" : "Time";

                    Console.WriteLine($"{i + 1}. {w.NazwaGracza} | {probText}: {w.LiczbaProb} | {czasText}: {w.CzasWSekundach}s {znacznikNGPlus}");
                }
            }

            Console.WriteLine(jezyk == "PL" ? "\nWcisnij Enter, aby wrocic..." : "\nPress Enter to return...");
            Console.ReadLine();
        }
    }
}
