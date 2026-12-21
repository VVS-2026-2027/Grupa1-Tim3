using ESportskiCentar.Helpers;
using ESportskiCentar.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ESportskiCentar.Tests
{
    [TestClass]
    public sealed class CijenaRezervacijeTests
    {
        // fiksna varijabla "sada" da testovi ne zavise od stvarnog datuma
        private static readonly DateTime Sada = new DateTime(2026, 12, 15, 10, 0, 0);

        private static List<Popust> Popusti(params (int prag, double procenat)[] lista)
        {
            var popusti = new List<Popust>();
            foreach (var p in lista)
                popusti.Add(new Popust { potrebanBrojRezervacija = p.prag, procenat = p.procenat });
            return popusti;
        }
        
        // Statement coverage - "throw" (negativna cijena). Put P1: 1-2-16
        [TestMethod]
        public void IzracunajKonacnuCijenu_NegativnaCijena_BacaIzuzetak()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                CijenaRezervacije.IzracunajKonacnuCijenu(-10, new List<DateTime>(), Popusti(), Sada));
        }

        // Statement coverage: sve ostalo (brojRezervacija++, najveciProcenat = procenat, najveciProcenat = 100). Put P6
        [TestMethod]
        public void IzracunajKonacnuCijenu_RezervacijaUMjesecu_PopustVeciOd100_CijenaNula()
        {
            var rezervacije = new List<DateTime> { new DateTime(2026, 12, 3) };
            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(50, rezervacije, Popusti((1, 150)), Sada);
            Assert.AreEqual(0, rezultat, 0.001);
        }

        // Branch coverage: obje petlje se odmah preskacu, if (najveciProcenat > 100) false. Put P2
        [TestMethod]
        public void IzracunajKonacnuCijenu_BezRezervacijaIBezPopusta_VracaOsnovnuCijenu()
        {
            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(50, new List<DateTime>(), Popusti(), Sada);
            Assert.AreEqual(50, rezultat, 0.001);
        }

        // Branch coverage: uslov mjeseca je false (rezervacija ), prag popusta nije ispunjen. Put P3
        [TestMethod]
        public void IzracunajKonacnuCijenu_RezervacijaIzDrugogMjeseca_NeDobijaPopust()
        {
            var rezervacije = new List<DateTime> { new DateTime(2026, 11, 20) };
            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(50, rezervacije, Popusti((1, 10)), Sada);
            Assert.AreEqual(50, rezultat, 0.001);
        }

        // Branch coverage: mjesec isti, ali godina razlicita (uslov godine false). Put P4
        [TestMethod]
        public void IzracunajKonacnuCijenu_RezervacijaIzDrugeGodine_NeDobijaPopust()
        {
            var rezervacije = new List<DateTime> { new DateTime(2025, 12, 20) };
            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(50, rezervacije, Popusti((1, 10)), Sada);
            Assert.AreEqual(50, rezultat, 0.001);
        }

        // Branch coverage: drugi popust ima manji procenat -> grana "procenat > najveciProcenat" false. Put P7
        [TestMethod]
        public void IzracunajKonacnuCijenu_DvaPopusta_ZadrzavaVeciProcenat()
        {
            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(50, new List<DateTime>(), Popusti((0, 20), (0, 10)), Sada);
            Assert.AreEqual(40, rezultat, 0.001);
        }

        // Condition Coverage i MCDC (uslov mjesec && godina)

        // Condition coverage: svaki pojedinacni uslov (Month ==, Year ==) bude i true i false.
        // MCDC: prva 3 reda - (T,T)=broji, (F,T)=ne broji, (T,F)=ne broji
        [TestMethod]
        [DataRow(2026, 12, 45.0)]  // mjesec T, godina T
        [DataRow(2026, 11, 50.0)]  // mjesec F, godina T
        [DataRow(2025, 12, 50.0)]  // mjesec T, godina F
        [DataRow(2025, 11, 50.0)]  // mjesec F, godina F
        public void IzracunajKonacnuCijenu_KombinacijeUslovaMjesecGodina(int godina, int mjesec, double ocekivano)
        {
            var rezervacije = new List<DateTime> { new DateTime(godina, mjesec, 10) };
            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(50, rezervacije, Popusti((1, 10)), Sada);
            Assert.AreEqual(ocekivano, rezultat, 0.001);
        }

        // MCDC (uslov brojRezervacija >= prag && procenat > najveciProcenat) 

        // MCDC: (T,T) - popust se primjenjuje. Put P5
        [TestMethod]
        public void IzracunajKonacnuCijenu_MCDC_PragIspunjenIVeciProcenat()
        {
            var rezervacije = new List<DateTime> { new DateTime(2026, 12, 1) };
            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(50, rezervacije, Popusti((1, 10)), Sada);
            Assert.AreEqual(45, rezultat, 0.001);
        }

        // MCDC: (F,T) - prag nije ispunjen, popust se ne primjenjuje
        [TestMethod]
        public void IzracunajKonacnuCijenu_MCDC_PragNijeIspunjen()
        {
            var rezervacije = new List<DateTime> { new DateTime(2026, 12, 1) };
            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(50, rezervacije, Popusti((3, 10)), Sada);
            Assert.AreEqual(50, rezultat, 0.001);
        }

        // MCDC: (T,F) - prag ispunjen, ali procenat nije veći od već nađenog
        [TestMethod]
        public void IzracunajKonacnuCijenu_MCDC_PragIspunjenAliManjiProcenat()
        {
            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(50, new List<DateTime>(), Popusti((0, 30), (0, 10)), Sada);
            Assert.AreEqual(35, rezultat, 0.001);
        }

        // Loop coverage (petlja rezervacija): 0, 1, 2 i više prolaza (5)
        [TestMethod]
        [DataRow(0, 50.0)]
        [DataRow(1, 45.0)]
        [DataRow(2, 40.0)]
        [DataRow(5, 35.0)]
        public void IzracunajKonacnuCijenu_PetljaRezervacija_RazlicitBrojProlaza(int brojRezervacija, double ocekivano)
        {
            var rezervacije = new List<DateTime>();
            for (int i = 0; i < brojRezervacija; i++)
                rezervacije.Add(new DateTime(2026, 12, 1 + i));

            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(50, rezervacije, Popusti((1, 10), (2, 20), (5, 30)), Sada);
            Assert.AreEqual(ocekivano, rezultat, 0.001);
        }

        // Loop coverage (petlja popusta): 0, 1, 2 i više prolaza (4)
        [TestMethod]
        [DataRow(0, 50.0)]
        [DataRow(1, 47.5)]
        [DataRow(2, 45.0)]
        [DataRow(4, 40.0)]
        public void IzracunajKonacnuCijenu_PetljaPopusta_RazlicitBrojProlaza(int brojPopusta, double ocekivano)
        {
            var popusti = new List<Popust>();
            for (int i = 1; i <= brojPopusta; i++)
                popusti.Add(new Popust { potrebanBrojRezervacija = 0, procenat = 5 * i });

            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(50, new List<DateTime>(), popusti, Sada);
            Assert.AreEqual(ocekivano, rezultat, 0.001);
        } 

        // Path coverage: rezervacija se broji, ali nema nijednog popusta. Put P8
        [TestMethod]
        public void IzracunajKonacnuCijenu_RezervacijaUMjesecuBezPopusta_VracaOsnovnuCijenu()
        {
            var rezervacije = new List<DateTime> { new DateTime(2026, 12, 1) };
            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(50, rezervacije, Popusti(), Sada);
            Assert.AreEqual(50, rezultat, 0.001);
        }

        // Path coverage: popust sa pragom 0 važi i bez ijedne rezervacije. Put P9
        [TestMethod]
        public void IzracunajKonacnuCijenu_PopustSaPragomNula_PrimjenjujeSeBezRezervacija()
        {
            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(50, new List<DateTime>(), Popusti((0, 10)), Sada);
            Assert.AreEqual(45, rezultat, 0.001);
        }

        // Dataflow coverage

        // Data flow: varijabla "cijena" definisana - koristena u Math.Round (zaokruživanje na 2 decimale)
        [TestMethod]
        public void IzracunajKonacnuCijenu_DataFlow_ZaokruzivanjeNaDvijeDecimale()
        {
            double rezultat = CijenaRezervacije.IzracunajKonacnuCijenu(33.33, new List<DateTime>(), Popusti((0, 10)), Sada);
            Assert.AreEqual(30.0, rezultat, 0.0001);  // 29.997 -> 30.00
        }

        // ---------------- REGRESIJA ZA CODE TUNING / REFAKTORING ----------------

        // Sve verzije metode (tuning 1-3 i refaktoring 4) moraju vratiti isti rezultat kao originalna metoda
        //[TestMethod]
        //public void SveVerzije_DajuIstiRezultatKaoOriginal()
        //{
        //    var rezervacije = new List<DateTime>
        //    {
        //        new DateTime(2026, 12, 1), new DateTime(2026, 12, 5), new DateTime(2026, 11, 5),
        //        new DateTime(2025, 12, 5), new DateTime(2026, 12, 9)
        //    };
        //    var popusti = Popusti((1, 5), (2, 10), (3, 15), (10, 50));

        //    double original = CijenaRezervacije.IzracunajKonacnuCijenu(80, rezervacije, popusti, Sada);

        //    Assert.AreEqual(original, CijenaRezervacije.IzracunajKonacnuCijenu1(80, rezervacije, popusti, Sada), 0.001);
        //    Assert.AreEqual(original, CijenaRezervacije.IzracunajKonacnuCijenu2(80, rezervacije, popusti, Sada), 0.001);
        //    Assert.AreEqual(original, CijenaRezervacije.IzracunajKonacnuCijenu3(80, rezervacije, popusti, Sada), 0.001);
        //    Assert.AreEqual(original, CijenaRezervacije.IzracunajKonacnuCijenu4(80, rezervacije, popusti, Sada), 0.001);
        //}
    }
}