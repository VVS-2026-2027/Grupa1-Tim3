using ESportskiCentar.Helpers;
using ESportskiCentar.Models;

namespace ESportskiCentar.Tests
{
    [TestClass]
    public class IzvjestajStatistikaTests
    {
        private readonly DateTime _datumOd = new DateTime(2026, 6, 1);
        private readonly DateTime _datumDo = new DateTime(2026, 6, 30);

        // pomocna metoda za kreiranje rezervacije sa opcionim navigacionim objektima
        private static Rezervacija NapraviRezervaciju(
            DateTime vrijeme,
            double cijena,
            Status status = Status.IZVRSENA,
            bool popust = false,
            Sport sport = Sport.FUDBAL,
            bool terminNull = false,
            bool terenNull = false)
        {
            Termin? termin = terminNull
                ? null
                : new Termin
                {
                    datum = vrijeme,
                    cijena = cijena,
                    Teren = terenNull ? null : new Teren { naziv = "Teren 1", sport = sport }
                };

            return new Rezervacija
            {
                vrijemeRezervacije = vrijeme,
                konacnaCijena = cijena,
                status = status,
                primjenjenPopust = popust,
                korisnikID = "korisnik-1",
                Termin = termin
            };
        }

        // White-box: pokrivenost iskaza, pokrivenost grana, putanja P1
        // slucaj: rezervacije == null baca ArgumentNullException
        [TestMethod]
        public void IzracunajStatistiku_NullLista_BacaArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() =>
                IzvjestajStatistika.IzracunajStatistiku(null!, _datumOd, _datumDo));
        }

        // White-box: pokrivenost petlji (0 iteracija), pokrivenost toka podataka (statistika), putanja P2
        // slucaj: prazna lista vraca praznu statistiku
        [TestMethod]
        public void IzracunajStatistiku_PraznaLista_VracaPraznuStatistiku()
        {
            var rezultat = IzvjestajStatistika.IzracunajStatistiku(
                new List<Rezervacija>(), _datumOd, _datumDo);

            Assert.AreEqual(0, rezultat.UkupnoRezervacija);
            Assert.AreEqual(0.0, rezultat.UkupnaZarada, 0.001);
            Assert.AreEqual(0.0, rezultat.ProsjecnaCijena, 0.001);
            Assert.AreEqual(0.0, rezultat.NajskupljaCijena, 0.001);
            Assert.AreEqual(0, rezultat.ZaradaPoSportu.Count);
        }

        // White-box: pokrivenost iskaza, pokrivenost grana, pokrivenost petlji (1 iteracija),
        // pokrivenost uslova i MCDC (F||F, T&&T), putanja P3
        // slucaj: bazna putanja - jedna vazeca rezervacija, IZVRSENA, bez popusta, novi sport
        [TestMethod]
        public void IzracunajStatistiku_JednaVazecaIzvrsenaBezPopusta_RacunaStatistiku()
        {
            var lista = new List<Rezervacija>
            {
                NapraviRezervaciju(new DateTime(2026, 6, 10), 50.0, Status.IZVRSENA, false, Sport.FUDBAL)
            };

            var rezultat = IzvjestajStatistika.IzracunajStatistiku(lista, _datumOd, _datumDo);

            Assert.AreEqual(1, rezultat.UkupnoRezervacija);
            Assert.AreEqual(50.0, rezultat.UkupnaZarada, 0.001);
            Assert.AreEqual(50.0, rezultat.ProsjecnaCijena, 0.001);
            Assert.AreEqual(50.0, rezultat.NajskupljaCijena, 0.001);
            Assert.AreEqual(1, rezultat.Izvrsenih);
            Assert.AreEqual(0, rezultat.NaCekanju);
            Assert.AreEqual(0, rezultat.SaPopustom);
            Assert.AreEqual(50.0, rezultat.ZaradaPoSportu["FUDBAL"], 0.001);
        }

        // White-box: pokrivenost iskaza, pokrivenost grana (else za status), putanja P4
        // slucaj: vazeca rezervacija sa statusom CEKANJE
        [TestMethod]
        public void IzracunajStatistiku_VazecaNaCekanju_BrojiNaCekanju()
        {
            var lista = new List<Rezervacija>
            {
                NapraviRezervaciju(new DateTime(2026, 6, 10), 40.0, Status.CEKANJE, false, Sport.FUDBAL)
            };

            var rezultat = IzvjestajStatistika.IzracunajStatistiku(lista, _datumOd, _datumDo);

            Assert.AreEqual(0, rezultat.Izvrsenih);
            Assert.AreEqual(1, rezultat.NaCekanju);
            Assert.AreEqual(0, rezultat.SaPopustom);
        }

        // White-box: pokrivenost iskaza, pokrivenost grana (true za popust), putanja P5
        // slucaj: vazeca rezervacija sa primijenjenim popustom
        [TestMethod]
        public void IzracunajStatistiku_VazecaSaPopustom_BrojiPopust()
        {
            var lista = new List<Rezervacija>
            {
                NapraviRezervaciju(new DateTime(2026, 6, 10), 30.0, Status.IZVRSENA, true, Sport.FUDBAL)
            };

            var rezultat = IzvjestajStatistika.IzracunajStatistiku(lista, _datumOd, _datumDo);

            Assert.AreEqual(1, rezultat.Izvrsenih);
            Assert.AreEqual(1, rezultat.SaPopustom);
            Assert.AreEqual(30.0, rezultat.UkupnaZarada, 0.001);
        }

        // White-box: pokrivenost grana, pokrivenost uslova i MCDC (T||F), granicne vrijednosti, putanja P6
        // slucaj: jedina rezervacija je prije datumOd (preskace se)
        [TestMethod]
        [DataRow(-1)]
        [DataRow(-7)]
        public void IzracunajStatistiku_PrijeDatumOd_PreskaceSe(int offsetDana)
        {
            var lista = new List<Rezervacija>
            {
                NapraviRezervaciju(_datumOd.AddDays(offsetDana), 50.0)
            };

            var rezultat = IzvjestajStatistika.IzracunajStatistiku(lista, _datumOd, _datumDo);

            Assert.AreEqual(0, rezultat.UkupnoRezervacija);
        }

        // White-box: pokrivenost grana, pokrivenost uslova i MCDC (F||T), granicne vrijednosti, putanja P7
        // slucaj: jedina rezervacija je poslije datumDo (preskace se)
        [TestMethod]
        [DataRow(1)]
        [DataRow(7)]
        public void IzracunajStatistiku_PoslijeDatumDo_PreskaceSe(int offsetDana)
        {
            var lista = new List<Rezervacija>
            {
                NapraviRezervaciju(_datumDo.AddDays(offsetDana), 50.0)
            };

            var rezultat = IzvjestajStatistika.IzracunajStatistiku(lista, _datumOd, _datumDo);

            Assert.AreEqual(0, rezultat.UkupnoRezervacija);
        }

        // White-box: pokrivenost grana (false za najskuplju), pokrivenost petlji (2 iteracije),
        // pokrivenost toka podataka (najskuplja), putanja P8
        // slucaj: dvije vazece rezervacije, druga nije skuplja, razliciti sportovi
        [TestMethod]
        public void IzracunajStatistiku_DvijeVazeceDrugaJeftinija_ZadrzavaPrvuNajskuplju()
        {
            var lista = new List<Rezervacija>
            {
                NapraviRezervaciju(new DateTime(2026, 6, 5), 60.0, Status.IZVRSENA, false, Sport.FUDBAL),
                NapraviRezervaciju(new DateTime(2026, 6, 15), 40.0, Status.IZVRSENA, false, Sport.TENIS)
            };

            var rezultat = IzvjestajStatistika.IzracunajStatistiku(lista, _datumOd, _datumDo);

            Assert.AreEqual(2, rezultat.UkupnoRezervacija);
            Assert.AreEqual(100.0, rezultat.UkupnaZarada, 0.001);
            Assert.AreEqual(50.0, rezultat.ProsjecnaCijena, 0.001);
            Assert.AreEqual(60.0, rezultat.NajskupljaCijena, 0.001);
            Assert.AreEqual(60.0, rezultat.ZaradaPoSportu["FUDBAL"], 0.001);
            Assert.AreEqual(40.0, rezultat.ZaradaPoSportu["TENIS"], 0.001);
        }

        // White-box: pokrivenost petlji (continue u obje petlje), pokrivenost uslova, putanja P9
        // slucaj: prva rezervacija prije datumOd, druga vazeca
        [TestMethod]
        public void IzracunajStatistiku_PrvaPrijeDatumOdDrugaVazeca_PreskacePrvu()
        {
            var lista = new List<Rezervacija>
            {
                NapraviRezervaciju(_datumOd.AddDays(-2), 100.0, Status.IZVRSENA, false, Sport.FUDBAL),
                NapraviRezervaciju(new DateTime(2026, 6, 12), 55.0, Status.IZVRSENA, false, Sport.KOSARKA)
            };

            var rezultat = IzvjestajStatistika.IzracunajStatistiku(lista, _datumOd, _datumDo);

            Assert.AreEqual(1, rezultat.UkupnoRezervacija);
            Assert.AreEqual(55.0, rezultat.UkupnaZarada, 0.001);
            Assert.AreEqual(1, rezultat.ZaradaPoSportu.Count);
            Assert.AreEqual(55.0, rezultat.ZaradaPoSportu["KOSARKA"], 0.001);
        }

        // White-box: pokrivenost petlji (continue u obje petlje), pokrivenost uslova, putanja P10
        // slucaj: prva rezervacija poslije datumDo, druga vazeca
        [TestMethod]
        public void IzracunajStatistiku_PrvaPoslijeDatumDoDrugaVazeca_PreskacePrvu()
        {
            var lista = new List<Rezervacija>
            {
                NapraviRezervaciju(_datumDo.AddDays(2), 100.0, Status.IZVRSENA, false, Sport.FUDBAL),
                NapraviRezervaciju(new DateTime(2026, 6, 12), 45.0, Status.IZVRSENA, false, Sport.PADEL)
            };

            var rezultat = IzvjestajStatistika.IzracunajStatistiku(lista, _datumOd, _datumDo);

            Assert.AreEqual(1, rezultat.UkupnoRezervacija);
            Assert.AreEqual(45.0, rezultat.UkupnaZarada, 0.001);
            Assert.AreEqual(1, rezultat.ZaradaPoSportu.Count);
            Assert.AreEqual(45.0, rezultat.ZaradaPoSportu["PADEL"], 0.001);
        }

        // White-box: pokrivenost grana, pokrivenost uslova i MCDC (F&&-), putanja P11
        // slucaj: vazeca rezervacija, ali Termin == null
        [TestMethod]
        public void IzracunajStatistiku_TerminNull_NeDodajeUZaraduPoSportu()
        {
            var lista = new List<Rezervacija>
            {
                NapraviRezervaciju(new DateTime(2026, 6, 10), 50.0, terminNull: true)
            };

            var rezultat = IzvjestajStatistika.IzracunajStatistiku(lista, _datumOd, _datumDo);

            Assert.AreEqual(1, rezultat.UkupnoRezervacija);
            Assert.AreEqual(50.0, rezultat.UkupnaZarada, 0.001);
            Assert.AreEqual(0, rezultat.ZaradaPoSportu.Count);
        }

        // White-box: pokrivenost grana, pokrivenost uslova i MCDC (T&&F), putanja P12
        // slucaj: vazeca rezervacija, Termin postoji, ali Termin.Teren == null
        [TestMethod]
        public void IzracunajStatistiku_TerenNull_NeDodajeUZaraduPoSportu()
        {
            var lista = new List<Rezervacija>
            {
                NapraviRezervaciju(new DateTime(2026, 6, 10), 50.0, terenNull: true)
            };

            var rezultat = IzvjestajStatistika.IzracunajStatistiku(lista, _datumOd, _datumDo);

            Assert.AreEqual(1, rezultat.UkupnoRezervacija);
            Assert.AreEqual(50.0, rezultat.UkupnaZarada, 0.001);
            Assert.AreEqual(0, rezultat.ZaradaPoSportu.Count);
        }
        public static IEnumerable<object[]> ViseRezervacijaIstiSport => new[]
        {
            new object[] { 40.0, 80.0, 80.0, 60.0 },
            new object[] { 33.33, 66.67, 66.67, 50.0 }
        };
        // White-box: pokrivenost iskaza, pokrivenost grana (ContainsKey true), pokrivenost petlji,
        // pokrivenost toka podataka (zaradaPoSportu, najskuplja), putanja P13
        // slucaj: dvije vazece rezervacije, druga skuplja, isti sport
        [TestMethod]
        [DynamicData(nameof(ViseRezervacijaIstiSport))]
        public void IzracunajStatistiku_DvijeVazeceIstiSportDrugaSkuplja_SabiraZaradu(
            double prvaCijena, double drugaCijena, double ocekivaniMax, double ocekivaniProsjek)
        {
            var lista = new List<Rezervacija>
            {
                NapraviRezervaciju(new DateTime(2026, 6, 5), prvaCijena, Status.IZVRSENA, false, Sport.FUDBAL),
                NapraviRezervaciju(new DateTime(2026, 6, 15), drugaCijena, Status.IZVRSENA, false, Sport.FUDBAL)
            };

            var rezultat = IzvjestajStatistika.IzracunajStatistiku(lista, _datumOd, _datumDo);

            Assert.AreEqual(2, rezultat.UkupnoRezervacija);
            Assert.AreEqual(prvaCijena + drugaCijena, rezultat.UkupnaZarada, 0.001);
            Assert.AreEqual(ocekivaniMax, rezultat.NajskupljaCijena, 0.001);
            Assert.AreEqual(ocekivaniProsjek, rezultat.ProsjecnaCijena, 0.001);
            Assert.AreEqual(1, rezultat.ZaradaPoSportu.Count);
            Assert.AreEqual(prvaCijena + drugaCijena, rezultat.ZaradaPoSportu["FUDBAL"], 0.001);
        }

        // White-box: pokrivenost petlji (2+ iteracije), pokrivenost toka podataka (zaradaPoSportu), putanja P14
        // slucaj: dvije vazece rezervacije, druga skuplja, razliciti sportovi
        [TestMethod]
        public void IzracunajStatistiku_DvijeVazeceRazlicitiSportoviDrugaSkuplja_AzuriraNajskuplju()
        {
            var lista = new List<Rezervacija>
            {
                NapraviRezervaciju(new DateTime(2026, 6, 5), 30.0, Status.IZVRSENA, false, Sport.FUDBAL),
                NapraviRezervaciju(new DateTime(2026, 6, 15), 70.0, Status.IZVRSENA, false, Sport.TENIS)
            };

            var rezultat = IzvjestajStatistika.IzracunajStatistiku(lista, _datumOd, _datumDo);

            Assert.AreEqual(2, rezultat.UkupnoRezervacija);
            Assert.AreEqual(100.0, rezultat.UkupnaZarada, 0.001);
            Assert.AreEqual(50.0, rezultat.ProsjecnaCijena, 0.001);
            Assert.AreEqual(70.0, rezultat.NajskupljaCijena, 0.001);
            Assert.AreEqual(30.0, rezultat.ZaradaPoSportu["FUDBAL"], 0.001);
            Assert.AreEqual(70.0, rezultat.ZaradaPoSportu["TENIS"], 0.001);
        }

        [TestMethod]
        public void PokreniMjerenje()
        {
            BenchmarkDotNet.Running.BenchmarkRunner.Run<IzvjestajStatistikaBenchmarks>();
        }
    }
}