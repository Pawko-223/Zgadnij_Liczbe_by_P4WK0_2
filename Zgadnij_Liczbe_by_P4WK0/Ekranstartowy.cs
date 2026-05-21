using System;

namespace Zgadnij_Liczbe_by_P4WK0
{
    class Ekranstartowy
    {
        private Ustawienia opcje = new Ustawienia();
        private HallOfFame rekordy = new HallOfFame();

        public void WyswietlEkran()
        {
            while (true)
            {
                string j = opcje.Jezyk;
                Console.Clear();
                Console.WriteLine("=================================");
                Console.WriteLine(j == "PL" ? "        ZGADNIJ LICZBE 2         " : "       GUESS THE NUMBER 2        ");
                Console.WriteLine("=================================");
                Console.WriteLine(j == "PL" ? "1. Nowa Gra" : "1. New Game");

                if (rekordy.CzySaJakiesWyniki())
                {
                    Console.WriteLine(j == "PL" ? "2. Hall of Fame (TOP 5)" : "2. Hall of Fame (Best Scores)");
                }

                Console.WriteLine(j == "PL" ? "3. Ustawienia" : "3. Settings");
                Console.WriteLine(j == "PL" ? "4. Wyjscie z gry" : "4. Exit Game");
                Console.WriteLine("=================================");
                Console.Write(j == "PL" ? "Wybierz opcje: " : "Choose an option: ");

                string wybor = Console.ReadLine();

                switch (wybor)
                {
                    case "1":
                        Rozgrywka gra = new Rozgrywka(opcje, rekordy);
                        gra.Uruchom();
                        break;
                    case "2":
                        if (rekordy.CzySaJakiesWyniki())
                        {
                            rekordy.PokazEkranWynikow(j);
                        }
                        else
                        {
                            Console.WriteLine(j == "PL" ? "\nNiepoprawny wybor! Wcisnij Enter i sprobuj ponownie." : "\nInvalid choice! Press Enter and try again.");
                            Console.ReadLine();
                        }
                        break;
                    case "3":
                        EkranUstawien();
                        break;
                    case "4":
                        Console.WriteLine(j == "PL" ? "\nDo zobaczenia!" : "\nSee you later!");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine(j == "PL" ? "\nNiepoprawny wybor! Wcisnij Enter i sprobuj ponownie." : "\nInvalid choice! Press Enter and try again.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void EkranUstawien()
        {
            while (true)
            {
                string j = opcje.Jezyk;
                Console.Clear();
                Console.WriteLine(j == "PL" ? "=========== USTAWIENIA ===========" : "=========== SETTINGS ===========");

                string jezykGry = j == "PL" ? "Jezyk gry" : "Game language";
                Console.WriteLine($"1. {jezykGry}: [{opcje.Jezyk}]");

                string trybZakladuStr = j == "PL" ? "Pytaj o tryb zakladu" : "Ask for bet mode";
                string takNie = "";
                if (j == "PL") takNie = opcje.PytajOZaklad ? "TAK" : "NIE";
                else takNie = opcje.PytajOZaklad ? "YES" : "NO";

                Console.WriteLine($"2. {trybZakladuStr}: [{takNie}]");

                Console.WriteLine(j == "PL" ? "3. Wyczysc Hall of Fame" : "3. Clear Hall of Fame");
                Console.WriteLine(j == "PL" ? "4. Powrot do Menu Glownego" : "4. Return to Main Menu");
                Console.WriteLine("==================================");
                Console.Write(j == "PL" ? "Wybierz opcje (1-4): " : "Choose an option (1-4): ");

                string wybor = Console.ReadLine();

                switch (wybor)
                {
                    case "1":
                        opcje.PrzelaczJezyk();
                        break;
                    case "2":
                        opcje.PrzelaczTrybZakladu();
                        break;
                    case "3":
                        Console.Write(j == "PL" ? "\nCzy na pewno chcesz usunac WSZYSTKIE rekordy? (T/N): " : "\nAre you sure you want to delete ALL records? (Y/N): ");
                        string potwierdzenie = Console.ReadLine().ToUpper();
                        if (potwierdzenie == "T" || potwierdzenie == "Y")
                        {
                            rekordy.WyczyscWszystko();
                            Console.WriteLine(j == "PL" ? "Rekordy zostaly usuniete! (Wcisnij Enter)" : "Records have been deleted! (Press Enter)");
                            Console.ReadLine();
                        }
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine(j == "PL" ? "\nNiepoprawny wybor! Wcisnij Enter." : "\nInvalid choice! Press Enter.");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}
