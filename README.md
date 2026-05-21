# Zgadnij Liczbe 2

Projekt zaliczeniowy napisany w C#. Jest to sequel gry "Zgadnij liczbe" z dodatkowymi ustawieniami, Hall of Fame oraz trybem Nowa Gra Plus.

## Jak uruchomic gre

1. Otworz projekt w Visual Studio.
2. Uruchom projekt `Zgadnij_Liczbe_by_P4WK0`.
3. W menu glownym wybierz `Nowa Gra`.

## Zasady gry

Gracz wybiera poziom trudnosci:

- latwy: liczby od 1 do 50,
- sredni: liczby od 1 do 100,
- trudny: liczby od 1 do 250.

Celem gry jest odgadniecie ukrytej liczby. Po kazdej probie gra informuje, czy podana liczba jest za mala, czy za duza. Na ekranie wyswietlany jest aktualny numer proby.

## Tryby gry

### Gra standardowa

Klasyczny tryb gry, w ktorym ukryta liczba pozostaje taka sama przez cala rozgrywke.

### Nowa Gra Plus

W tym trybie ukryta liczba jest losowana ponownie:

- co 8 prob na poziomie latwym,
- co 7 prob na poziomie srednim,
- co 6 prob na poziomie trudnym.

W trybie Nowa Gra Plus tryb zakladu jest niedostepny.

## Tryb zakladu

W grze standardowej gracz moze wybrac limit prob. Jesli nie odgadnie liczby przed przekroczeniem limitu, przegrywa rozgrywke.

## Hall of Fame

Hall of Fame przechowuje najlepsze wyniki osobno dla kazdego poziomu trudnosci. Wpis zawiera:

- imie gracza,
- liczbe prob,
- czas rozgrywki w sekundach,
- oznaczenie, czy wynik zostal uzyskany w trybie Nowa Gra Plus.

Wyniki sa sortowane najpierw po liczbie prob, a jesli liczba prob jest taka sama, wyzej znajduje sie gracz z krotszym czasem.

## Ustawienia

W menu ustawien mozna:

- zmienic jezyk gry: PL / EN,
- wlaczyc lub wylaczyc pytanie o tryb zakladu,
- wyczyscic Hall of Fame po potwierdzeniu decyzji.
