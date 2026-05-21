# Zgadnij Liczbę 2 🎮

Projekt zaliczeniowy z Podstaw Programowania. Jest to sequel klasycznej gry konsolowej "Zgadnij Liczbę", napisany w języku C# z wykorzystaniem paradygmatu programowania obiektowego (OOP). Gra została rozbudowana o nowe tryby, pomiar czasu, zaawansowane ustawienia oraz wielojęzyczność.

## 📝 Opis projektu

Gra polega na odgadnięciu ukrytej przez komputer liczby w jak najmniejszej liczbie prób oraz w jak najkrótszym czasie. Aplikacja podpowiada graczowi, czy podana wartość jest za duża, czy za mała, wykorzystując do tego losową pulę komunikatów. Wyniki najlepszych graczy są zapisywane w Hall of Fame z podziałem na poziomy trudności.

Projekt w pełni realizuje zasadę **"jedna klasa na plik"** i opiera się na przejrzystej strukturze obiektowej.

---

## 📖 Instrukcja do gry (Jak grać?)

1. **Uruchomienie:** Po uruchomieniu aplikacji zobaczysz Ekran Powitalny. Do nawigacji po menu używaj klawiatury numerycznej (wpisując odpowiednią cyfrę i zatwierdzając klawiszem `Enter`).
2. **Rozpoczęcie rozgrywki:** Z menu głównego wybierz `1. Nowa Gra`.
3. **Wybór trybu:** Gra zapyta o tryb (Standardowy lub Nowa Gra Plus).
4. **Wybór trudności:** Wybierz zakres losowanej liczby (Łatwy, Średni lub Trudny).
5. **Tryb zakładu:** Jeśli włączony (domyślnie), przed grą standardową zostaniesz zapytany, czy chcesz ustawić maksymalny limit prób. Przekroczenie go oznacza natychmiastową przegraną (Game Over).
6. **Zgadywanie:** Wpisuj swoje liczby. Gra poinformuje Cię, czy musisz celować wyżej, czy niżej.
7. **Zwycięstwo:** Po trafieniu prawidłowej liczby, system podsumuje Twoje próby oraz czas gry w sekundach. Zostaniesz poproszony o podanie imienia, które trafi do **Hall of Fame**.

---

## ⚙️ Tryby Gry i Poziomy Trudności

### Tryby Gry:

* **Standardowa (Zgadnij liczbę 1):** Klasyczna rozgrywka. Liczba jest losowana raz na początku gry.
* **Nowa Gra Plus (NG+):** Utrudniona wersja gry. Ukryta liczba jest **przelosowywana** w trakcie rozgrywki co określoną liczbę strzałów (w zależności od poziomu trudności). Tryb zakładu w tej opcji jest wyłączony. Wyniki uzyskane w tym trybie są specjalnie oznaczone `[*NOWA GRA PLUS*]` w Hall of Fame.

### Poziomy trudności:

* **Łatwy:** Zakres 1 - 50 (W trybie NG+ liczba zmienia się co **8 strzałów**).
* **Średni:** Zakres 1 - 100 (W trybie NG+ liczba zmienia się co **7 strzałów**).
* **Trudny:** Zakres 1 - 250 (W trybie NG+ liczba zmienia się co **6 strzałów**).

---

## 🏆 Hall of Fame (Tabela Wyników)

* Tablica najlepszych wyników (TOP 5) pojawia się w menu głównym **dopiero po rozegraniu pierwszej gry**.
* Wyniki są dzielone ze względu na poziomy trudności.
* Sortowanie odbywa się automatycznie: wygrywa gracz z **najmniejszą liczbą prób**. Jeśli gracze mają tyle samo prób, o wyższym miejscu decyduje **krótszy czas gry** (w sekundach).

---

## 🛠️ Ustawienia Gry

Z poziomu ekranu startowego możesz wejść w `Ustawienia`, gdzie masz na żywo podgląd aktualnej konfiguracji. Możesz tam:

* **Zmienić język gry (PL / EN):** Aplikacja natychmiast przetłumaczy całe menu, komunikaty oraz podpowiedzi podczas zgadywania.
* **Włączyć / Wyłączyć tryb zakładu:** Zdecyduj, czy gra ma pytać o limit prób przed rozpoczęciem standardowej rozgrywki.
* **Wyczyścić Hall of Fame:** Trwale usunąć wszystkie zapisane rekordy ze wszystkich poziomów trudności (wymaga wpisania potwierdzenia `T`/`Y`).

---

## 💻 Wymagania techniczne
.NET SDK (wersja wspierająca C# 8.0 lub wyżej)

Środowisko IDE, np. Visual Studio, Visual Studio Code lub Rider.

* .NET SDK (wersja wspierająca C# 8.0 lub wyżej)
* Środowisko IDE, np. Visual Studio, Visual Studio Code lub Rider.iu decyzji.
