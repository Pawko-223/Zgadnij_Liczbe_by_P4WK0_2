namespace Zgadnij_Liczbe_by_P4WK0
{
    class Ustawienia
    {
        public string Jezyk { get; set; } = "PL";
        public bool PytajOZaklad { get; set; } = true;

        public void PrzelaczJezyk()
        {
            Jezyk = (Jezyk == "PL") ? "EN" : "PL";
        }

        public void PrzelaczTrybZakladu()
        {
            PytajOZaklad = !PytajOZaklad;
        }
    }
}
