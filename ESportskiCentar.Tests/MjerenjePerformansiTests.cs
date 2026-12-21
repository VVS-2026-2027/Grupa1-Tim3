using System.Diagnostics;
using ESportskiCentar.Helpers;
using ESportskiCentar.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ESportskiCentar.Tests
{
    // Mjerenje za code tuning: svaka verzija se pokrene 100 000 puta.
    [TestClass]
    public sealed class MjerenjePerformansiTests
    {
        private const int BrojPokretanja = 100000;

        private static readonly DateTime Sada = new DateTime(2026, 12, 15, 10, 0, 0);
        private static List<DateTime> rezervacije = new List<DateTime>();
        private static List<Popust> popusti = new List<Popust>();

        [ClassInitialize]
        public static void Pripremi(TestContext context)
        {
            // 1000 rezervacija: pola u ovom mjesecu, pola u prethodnim mjesecima
            rezervacije = new List<DateTime>();
            for (int i = 0; i < 1000; i++)
            {
                if (i % 2 == 0)
                    rezervacije.Add(Sada.AddDays(-(i % 14)));
                else
                    rezervacije.Add(Sada.AddMonths(-1 - i % 24));
            }

            popusti = new List<Popust>
            {
                new Popust { potrebanBrojRezervacija = 3, procenat = 5 },
                new Popust { potrebanBrojRezervacija = 5, procenat = 10 },
                new Popust { potrebanBrojRezervacija = 10, procenat = 15 },
                new Popust { potrebanBrojRezervacija = 20, procenat = 20 }
            };
        }

        private static void Izmjeri(string naziv, Func<double, List<DateTime>, List<Popust>, DateTime, double> metoda)
        {
            // zagrijavanje (da JIT ne kvari prvo mjerenje)
            for (int i = 0; i < 1000; i++)
                metoda(40, rezervacije, popusti, Sada);

            long memorijaPrije = GC.GetAllocatedBytesForCurrentThread();
            var stoperica = Stopwatch.StartNew();

            for (int i = 0; i < BrojPokretanja; i++)
                metoda(40, rezervacije, popusti, Sada);

            stoperica.Stop();
            long memorija = GC.GetAllocatedBytesForCurrentThread() - memorijaPrije;

            Console.WriteLine($"{naziv}: ukupno {stoperica.ElapsedMilliseconds} ms, " +
                              $"{stoperica.Elapsed.TotalMilliseconds * 1000 / BrojPokretanja:F3} us po pozivu, " +
                              $"alocirano {memorija} B ukupno ({(double)memorija / BrojPokretanja:F2} B po pozivu)");
        }

        [TestMethod]
        public void Mjerenje_0_Baseline() => Izmjeri("Baseline", CijenaRezervacije.IzracunajKonacnuCijenu);
        [TestMethod]
        public void Mjerenje_1_MinimiziranjeRadaUPetlji() => Izmjeri("Tuning 1", CijenaRezervacije.IzracunajKonacnuCijenu1);

        [TestMethod]
        public void Mjerenje_2_RedukcijaJacineOperacija() => Izmjeri("Tuning 2", CijenaRezervacije.IzracunajKonacnuCijenu2);
        [TestMethod]
        public void Mjerenje_3_PrekidPetlje() => Izmjeri("Tuning 3", CijenaRezervacije.IzracunajKonacnuCijenu3);
        [TestMethod]
        public void Mjerenje_4_NakonRefaktoringa() => Izmjeri("Refaktoring", CijenaRezervacije.IzracunajKonacnuCijenu4);
    }
}