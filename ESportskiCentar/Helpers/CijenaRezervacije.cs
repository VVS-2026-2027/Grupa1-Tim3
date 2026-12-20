using ESportskiCentar.Models;

namespace ESportskiCentar.Helpers
{
    public static class CijenaRezervacije
    {
        public static double IzracunajKonacnuCijenu(double osnovnaCijena, List<DateTime> prethodneRezervacije, List<Popust> popusti, DateTime sada)
        {
            if (osnovnaCijena < 0)
                throw new ArgumentException("Cijena ne može biti negativna.");

            int brojRezervacija = 0;
            foreach (var vrijeme in prethodneRezervacije)
            {
                if (vrijeme.Month == sada.Month && vrijeme.Year == sada.Year)
                    brojRezervacija++;
            }

            double najveciProcenat = 0;
            foreach (var popust in popusti)
            {
                if (brojRezervacija >= popust.potrebanBrojRezervacija && popust.procenat > najveciProcenat)
                    najveciProcenat = popust.procenat;
            }

            if (najveciProcenat > 100)
                najveciProcenat = 100;

            double cijena = osnovnaCijena - osnovnaCijena * najveciProcenat / 100;
            return Math.Round(cijena, 2);
        }
    }
}