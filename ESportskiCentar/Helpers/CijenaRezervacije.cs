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

        //  Minimiziranje rada unutar petlje 
        public static double IzracunajKonacnuCijenu1(double osnovnaCijena, List<DateTime> prethodneRezervacije, List<Popust> popusti, DateTime sada)
        {
            if (osnovnaCijena < 0)
                throw new ArgumentException("Cijena ne može biti negativna.");

            int trenutniMjesec = sada.Month;   // izračunato jednom, van petlje
            int trenutnaGodina = sada.Year;

            int brojRezervacija = 0;
            foreach (var vrijeme in prethodneRezervacije)
            {
                if (vrijeme.Month == trenutniMjesec && vrijeme.Year == trenutnaGodina)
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

        // Redukcija jačine operacija
        public static double IzracunajKonacnuCijenu2(double osnovnaCijena, List<DateTime> prethodneRezervacije, List<Popust> popusti, DateTime sada)
        {
            if (osnovnaCijena < 0)
                throw new ArgumentException("Cijena ne može biti negativna.");

            // umjesto računanja Month i Year za svaki element, porede se samo dva datuma
            DateTime pocetakMjeseca = new DateTime(sada.Year, sada.Month, 1);
            DateTime pocetakSljedecegMjeseca = pocetakMjeseca.AddMonths(1);

            int brojRezervacija = 0;
            foreach (var vrijeme in prethodneRezervacije)
            {
                if (vrijeme >= pocetakMjeseca && vrijeme < pocetakSljedecegMjeseca)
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

        // ===== Tehnika 3: Prekid petlje čim je rezultat poznat (break) =====
        public static double IzracunajKonacnuCijenu3(double osnovnaCijena, List<DateTime> prethodneRezervacije, List<Popust> popusti, DateTime sada)
        {
            if (osnovnaCijena < 0)
                throw new ArgumentException("Cijena ne može biti negativna.");

            DateTime pocetakMjeseca = new DateTime(sada.Year, sada.Month, 1);
            DateTime pocetakSljedecegMjeseca = pocetakMjeseca.AddMonths(1);

            // najveći prag koji uopšte postoji - više rezervacija od toga ne treba brojati
            int najveciPrag = 0;
            foreach (var popust in popusti)
            {
                if (popust.potrebanBrojRezervacija > najveciPrag)
                    najveciPrag = popust.potrebanBrojRezervacija;
            }

            int brojRezervacija = 0;
            foreach (var vrijeme in prethodneRezervacije)
            {
                if (vrijeme >= pocetakMjeseca && vrijeme < pocetakSljedecegMjeseca)
                {
                    brojRezervacija++;
                    if (brojRezervacija >= najveciPrag)
                        break;
                }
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