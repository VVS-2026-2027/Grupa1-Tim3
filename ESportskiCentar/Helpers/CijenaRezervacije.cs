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

            int trenutniMjesec = sada.Month;   // izracunato jednom, van petlje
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

        // Redukcija jacine operacija
        public static double IzracunajKonacnuCijenu2(double osnovnaCijena, List<DateTime> prethodneRezervacije, List<Popust> popusti, DateTime sada)
        {
            if (osnovnaCijena < 0)
                throw new ArgumentException("Cijena ne može biti negativna.");

            // umjesto racunanja Month i Year za svaki element, porede se samo dva datuma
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

        // Prekid petlje čim je rezultat poznat
        public static double IzracunajKonacnuCijenu3(double osnovnaCijena, List<DateTime> prethodneRezervacije, List<Popust> popusti, DateTime sada)
        {
            if (osnovnaCijena < 0)
                throw new ArgumentException("Cijena ne može biti negativna.");

            DateTime pocetakMjeseca = new DateTime(sada.Year, sada.Month, 1);
            DateTime pocetakSljedecegMjeseca = pocetakMjeseca.AddMonths(1);

            // najveci prag koji uopste postoji - vise rezervacija od toga ne treba brojati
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

        // Nakon refactoringa
        private const double MaksimalniProcenat = 100;
        private const int BrojDecimala = 2;

        public static double IzracunajKonacnuCijenu4(double osnovnaCijena, List<DateTime> prethodneRezervacije, List<Popust> popusti, DateTime sada)
        {
            ProvjeriOsnovnuCijenu(osnovnaCijena);

            int najveciPrag = NajveciPotrebanBroj(popusti);
            int brojRezervacija = BrojRezervacijaUMjesecu(prethodneRezervacije, sada, najveciPrag);
            double procenat = NajveciDostupniProcenat(popusti, brojRezervacija);

            return PrimijeniPopust(osnovnaCijena, procenat);
        }

        private static void ProvjeriOsnovnuCijenu(double osnovnaCijena)
        {
            if (osnovnaCijena < 0)
                throw new ArgumentException("Cijena ne može biti negativna.");
        }

        private static int NajveciPotrebanBroj(List<Popust> popusti)
        {
            int najveciPrag = 0;
            foreach (var popust in popusti)
                najveciPrag = Math.Max(najveciPrag, popust.potrebanBrojRezervacija);
            return najveciPrag;
        }

        private static int BrojRezervacijaUMjesecu(List<DateTime> rezervacije, DateTime sada, int najveciPrag)
        {
            DateTime pocetakMjeseca = new DateTime(sada.Year, sada.Month, 1);
            DateTime pocetakSljedecegMjeseca = pocetakMjeseca.AddMonths(1);

            int broj = 0;
            foreach (var vrijeme in rezervacije)
            {
                if (!JeUMjesecu(vrijeme, pocetakMjeseca, pocetakSljedecegMjeseca))
                    continue;

                broj++;
                if (broj >= najveciPrag)
                    return broj;
            }
            return broj;
        }

        private static bool JeUMjesecu(DateTime vrijeme, DateTime pocetak, DateTime kraj)
        {
            return vrijeme >= pocetak && vrijeme < kraj;
        }

        private static double NajveciDostupniProcenat(List<Popust> popusti, int brojRezervacija)
        {
            double najveci = 0;
            foreach (var popust in popusti)
            {
                if (brojRezervacija >= popust.potrebanBrojRezervacija)
                    najveci = Math.Max(najveci, popust.procenat);
            }
            return Math.Min(najveci, MaksimalniProcenat);
        }

        private static double PrimijeniPopust(double osnovnaCijena, double procenat)
        {
            double cijena = osnovnaCijena - osnovnaCijena * procenat / MaksimalniProcenat;
            return Math.Round(cijena, BrojDecimala);
        }

    }
}