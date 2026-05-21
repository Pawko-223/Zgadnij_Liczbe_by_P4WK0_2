using System;
using System.Diagnostics;

namespace Zgadnij_Liczbe_by_P4WK0
{
    class Rozgrywka
    {
        private Ustawienia opcje;
        private HallOfFame rekordy;
        private static Random los = new Random();

        public Rozgrywka(Ustawienia u, HallOfFame h)
        {
            opcje = u;
            rekordy = h;
        }

        public void Uruchom()
        {
            string j = opcje.Jezyk;

            Console.Clear();
            Console.WriteLine(j == "PL" ? "=== WYBIERZ TRYB GRY ===" : "=== CHOOSE GAME MODE ===");
            Console.WriteLine(j == "PL" ? "1. Standardowa (Zgadnij liczbe 1)" : "1. Standard (Guess the number 1)");
            Console.WriteLine(j == "PL" ? "2. Nowa Gra Plus (Zmieniajaca sie liczba)" : "2. New Game Plus (Changing number)");
            Console.Write(j == "PL" ? "Wybierz (1-2): " : "Choose (1-2): ");

            string tryb = Console.ReadLine();

            if (tryb != "1" && tryb != "2")
            {
                Console.WriteLine(j == "PL" ? "Niepoprawny wybor! Wracam do menu..." : "Invalid choice! Returning to menu...");
                Console.ReadLine();
                return;
            }

            bool nowaGraPlus = (tryb == "2");

            Console.Clear();
            Console.WriteLine(j == "PL" ? "=== WYBIERZ POZIOM TRUDNOSCI ===" : "=== CHOOSE DIFFICULTY LEVEL ===");

            if (nowaGraPlus)
            {
                if (j == "PL")
                {
                    Console.WriteLine("1. Latwy (1-50) [NG+ przelosowanie co 8 strzalow]");
                    Console.WriteLine("2. Sredni (1-100) [NG+ przelosowanie co 7 strzalow]");
                    Console.WriteLine("3. Trudny (1-250) [NG+ przelosowanie co 6 strzalow]");
                }
                else
                {
                    Console.WriteLine("1. Easy (1-50) [NG+ reshuffle every 8 tries]");
                    Console.WriteLine("2. Medium (1-100) [NG+ reshuffle every 7 tries]");
                    Console.WriteLine("3. Hard (1-250) [NG+ reshuffle every 6 tries]");
                }
            }
            else
            {
                if (j == "PL")
                {
                    Console.WriteLine("1. Latwy (1-50)");
                    Console.WriteLine("2. Sredni (1-100)");
                    Console.WriteLine("3. Trudny (1-250)");
                }
                else
                {
                    Console.WriteLine("1. Easy (1-50)");
                    Console.WriteLine("2. Medium (1-100)");
                    Console.WriteLine("3. Hard (1-250)");
                }
            }

            Console.Write(j == "PL" ? "Wybierz (1-3): " : "Choose (1-3): ");

            if (!int.TryParse(Console.ReadLine(), out int poziom) || poziom < 1 || poziom > 3)
            {
                Console.WriteLine(j == "PL" ? "Niepoprawny wybor! Wracam do menu..." : "Invalid choice! Returning to menu...");
                Console.ReadLine();
                return;
            }

            int maxLiczba = 50;
            int limitPrzelosowania = 8;
            if (poziom == 2) { maxLiczba = 100; limitPrzelosowania = 7; }
            if (poziom == 3) { maxLiczba = 250; limitPrzelosowania = 6; }

            int maxProby = int.MaxValue;

            if (!nowaGraPlus && opcje.PytajOZaklad)
            {
                Console.Write(j == "PL" ? "\nCzy chcesz grac w trybie zakladu (limit prob)? (T/N): " : "\nDo you want to play in bet mode (try limit)? (Y/N): ");
                string decyzja = Console.ReadLine().ToUpper();
                if (decyzja == "T" || decyzja == "Y")
                {
                    while (true)
                    {
                        Console.Write(j == "PL" ? "Podaj maksymalna liczbe prob (>0): " : "Enter the maximum number of tries (>0): ");
                        if (int.TryParse(Console.ReadLine(), out maxProby) && maxProby > 0)
                        {
                            break;
                        }
                        Console.WriteLine(j == "PL" ? "Bledna wartosc! Podaj poprawna liczbe." : "Invalid value! Please enter a valid number.");
                    }
                }
            }

            int szukanaLiczba = los.Next(1, maxLiczba + 1);
            int oddaneStrzaly = 0;

            Stopwatch stoper = new Stopwatch();
            stoper.Start();

            while (true)
            {
                Console.WriteLine(j == "PL" ? $"\n--- Proba #{oddaneStrzaly + 1} ---" : $"\n--- Try #{oddaneStrzaly + 1} ---");
                Console.Write(j == "PL" ? $"Zgadnij liczbe (1 - {maxLiczba}): " : $"Guess the number (1 - {maxLiczba}): ");

                if (!int.TryParse(Console.ReadLine(), out int strzal))
                {
                    Console.WriteLine(j == "PL" ? "To nie jest poprawna liczba!" : "This is not a valid number!");
                    continue;
                }

                oddaneStrzaly++;

                if (strzal == szukanaLiczba)
                {
                    stoper.Stop();
                    int czasGry = (int)stoper.Elapsed.TotalSeconds;

                    if (j == "PL")
                    {
                        Console.WriteLine($"\nBRAWO! Zgadles liczbe {szukanaLiczba} w {oddaneStrzaly} probach!");
                        Console.WriteLine($"Zajelo Ci to: {czasGry} sekund.");
                    }
                    else
                    {
                        Console.WriteLine($"\nBRAVO! You guessed the number {szukanaLiczba} in {oddaneStrzaly} tries!");
                        Console.WriteLine($"It took you: {czasGry} seconds.");
                    }

                    string imie = "";
                    while (string.IsNullOrWhiteSpace(imie))
                    {
                        Console.Write(j == "PL" ? "\nPodaj swoje imie do Hall of Fame: " : "\nEnter your name for the Hall of Fame: ");
                        imie = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(imie))
                        {
                            Console.WriteLine(j == "PL" ? "Imie nie moze byc puste!" : "Name cannot be empty!");
                        }
                    }

                    Wynik nowyWynik = new Wynik(imie, oddaneStrzaly, czasGry, nowaGraPlus);
                    rekordy.DodajWynik(poziom, nowyWynik);

                    Console.WriteLine(j == "PL" ? "\nWynik zapisany! Wcisnij Enter by wrocic do menu." : "\nResult saved! Press Enter to return to menu.");
                    Console.ReadLine();
                    break;
                }
                else
                {
                    if (strzal < szukanaLiczba) WypiszPodpowiedz(false, j);
                    else WypiszPodpowiedz(true, j);

                    if (oddaneStrzaly >= maxProby)
                    {
                        stoper.Stop();
                        if (j == "PL")
                        {
                            Console.WriteLine($"\nPRZEGRANA! Przekroczono limit {maxProby} prob.");
                            Console.WriteLine($"Ukryta liczba to: {szukanaLiczba}");
                        }
                        else
                        {
                            Console.WriteLine($"\nGAME OVER! Exceeded the limit of {maxProby} tries.");
                            Console.WriteLine($"The hidden number was: {szukanaLiczba}");
                        }
                        Console.ReadLine();
                        break;
                    }

                    if (nowaGraPlus && oddaneStrzaly % limitPrzelosowania == 0)
                    {
                        if (j == "PL")
                        {
                            Console.WriteLine("\n[!!!] UWAGA [!!!] Magia Nowej Gry Plus...");
                            Console.WriteLine("Liczba zostala wylosowana na nowo!");
                        }
                        else
                        {
                            Console.WriteLine("\n[!!!] WARNING [!!!] New Game Plus Magic...");
                            Console.WriteLine("The number has been drawn again!");
                        }
                        szukanaLiczba = los.Next(1, maxLiczba + 1);
                    }
                }
            }
        }

        private void WypiszPodpowiedz(bool zaDuzo, string jezyk)
        {
            string[] zaMaloTekstyPL = { "Za malo!", "Zbyt niska liczba!", "Musisz dac wiecej!", "Pnij sie w gore!", "Liczba jest wieksza!" };
            string[] zaDuzoTekstyPL = { "Za duzo!", "Zbyt wysoka liczba!", "Zejdz nizej!", "Przesadziles!", "Liczba jest mniejsza!" };

            string[] zaMaloTekstyEN = { "Too little!", "Number too low!", "You must give more!", "Go up!", "The number is bigger!" };
            string[] zaDuzoTekstyEN = { "Too much!", "Number too high!", "Go down!", "You overdid it!", "The number is smaller!" };

            int losowyIndex = los.Next(0, 5);

            if (jezyk == "PL")
            {
                if (zaDuzo) Console.WriteLine(zaDuzoTekstyPL[losowyIndex]);
                else Console.WriteLine(zaMaloTekstyPL[losowyIndex]);
            }
            else
            {
                if (zaDuzo) Console.WriteLine(zaDuzoTekstyEN[losowyIndex]);
                else Console.WriteLine(zaMaloTekstyEN[losowyIndex]);
            }
        }
    }
}
