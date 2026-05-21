using System;

namespace Zgadnij_Liczbe_by_P4WK0
{
    public class Wynik : IComparable<Wynik>
    {
        public string NazwaGracza { get; set; }
        public int LiczbaProb { get; set; }
        public int CzasWSekundach { get; set; }
        public bool CzyNowaGraPlus { get; set; }

        public Wynik(string nazwa, int proby, int czas, bool ngPlus)
        {
            NazwaGracza = nazwa;
            LiczbaProb = proby;
            CzasWSekundach = czas;
            CzyNowaGraPlus = ngPlus;
        }

        public int CompareTo(Wynik inny)
        {
            int porownanieProb = LiczbaProb.CompareTo(inny.LiczbaProb);
            if (porownanieProb == 0)
            {
                return CzasWSekundach.CompareTo(inny.CzasWSekundach);
            }

            return porownanieProb;
        }
    }
}
