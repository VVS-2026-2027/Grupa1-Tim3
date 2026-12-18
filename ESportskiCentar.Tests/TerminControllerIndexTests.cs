using ESportskiCentar.Controllers;
using ESportskiCentar.Data;
using ESportskiCentar.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ESportskiCentar.Tests
{
    [TestClass]
    public class TerminControllerIndexTests
    {
        private ApplicationDbContext _kontekst = null!;
        private TerminController _kontroler = null!;

        // izvrsava se prije svakog testa
        [TestInitialize]
        public void Setup()
        {
            var opcije = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _kontekst = new ApplicationDbContext(opcije);
            _kontroler = new TerminController(_kontekst);
        }

        // brisanje resursa nakon svakog testa
        [TestCleanup]
        public void Cleanup()
        {
            _kontekst.Dispose();
        }

        // pokrivenost iskaza, pokrivenost grana,
        // pokrivenost petlji, pokrivenost toka podataka, putanja P1
        // slucaj: administrator bez filtera, prazna lista (0 iteracija)
        [TestMethod]
        public async Task Index_PraznaLista_VracaPraznuStatistiku()
        {
            PostaviUlogu("Administrator");

            var rezultat = await _kontroler.Index(null, null, null);

            Assert.IsInstanceOfType<ViewResult>(rezultat);

            var lista = (List<Termin>)((ViewResult)rezultat).Model!;

            Assert.AreEqual(0, lista.Count);
            Assert.IsTrue(_kontroler.ModelState.IsValid);
            Assert.AreEqual(0, (int)_kontroler.ViewData["BrojSlobodnih"]!);
            Assert.AreEqual(0, (int)_kontroler.ViewData["BrojZauzetih"]!);
            Assert.IsNull(_kontroler.ViewData["ProsjecnaCijena"]);
        }
        // White-box: pokrivenost iskaza, pokrivenost grana,
        // pokrivenost uslova, putanja P2
        // slucaj: datum kraja je prije datuma pocetka
        [TestMethod]
        public async Task Index_NeispravanRaspon_VracaViewSaGreskom()
        {
            PostaviUlogu("Administrator");

            var datumOd = DateTime.Today.AddDays(5);
            var datumDo = DateTime.Today.AddDays(2);

            var rezultat = await _kontroler.Index(datumOd, datumDo, null);

            Assert.IsInstanceOfType<ViewResult>(rezultat);

            var lista = (List<Termin>)((ViewResult)rezultat).Model!;

            Assert.AreEqual(0, lista.Count);
            Assert.IsFalse(_kontroler.ModelState.IsValid);

            Assert.AreEqual(
                "Datum kraja ne može biti prije datuma početka!",
                _kontroler.ModelState[string.Empty]!.Errors[0].ErrorMessage);
        }
        // White-box: pokrivenost iskaza, pokrivenost grana,
        // pokrivenost uslova, putanje P3 i P4
        // slucaj: obicni korisnik trazi termine u proslosti
        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public async Task Index_DatumUProslosti_VracaViewSaGreskom(bool pocetni)
        {
            PostaviUlogu("Korisnik");

            var datum = DateTime.Today.AddDays(-2);

            DateTime? datumOd = pocetni ? datum : null;
            DateTime? datumDo = pocetni ? null : datum;

            var rezultat = await _kontroler.Index(datumOd, datumDo, null);

            Assert.IsInstanceOfType<ViewResult>(rezultat);

            var lista = (List<Termin>)((ViewResult)rezultat).Model!;

            Assert.AreEqual(0, lista.Count);
            Assert.IsFalse(_kontroler.ModelState.IsValid);

            Assert.AreEqual(
                "Ne možete tražiti termine u prošlosti!",
                _kontroler.ModelState[string.Empty]!.Errors[0].ErrorMessage);
        }
        // White-box: pokrivenost grana, pokrivenost uslova,
        // MCDC, pokrivenost petlji, putanje P5 i P6
        // slucaj: radnik ili obicni korisnik bez filtera, prazna lista
        [TestMethod]
        [DataRow("Radnik")]
        [DataRow("Korisnik")]
        public async Task Index_OstaleUloge_VracaPraznuStatistiku(string uloga)
        {
            PostaviUlogu(uloga);

            var rezultat = await _kontroler.Index(null, null, null);

            Assert.IsInstanceOfType<ViewResult>(rezultat);

            var lista = (List<Termin>)((ViewResult)rezultat).Model!;

            Assert.AreEqual(0, lista.Count);
            Assert.IsTrue(_kontroler.ModelState.IsValid);
            Assert.AreEqual(0, (int)_kontroler.ViewData["BrojSlobodnih"]!);
            Assert.AreEqual(0, (int)_kontroler.ViewData["BrojZauzetih"]!);
            Assert.IsNull(_kontroler.ViewData["ProsjecnaCijena"]);
        }
        // White-box: pokrivenost iskaza, pokrivenost grana,
        // pokrivenost uslova, putanje P7, P8 i P9
        // slucaj: primjena razlicitih kombinacija datumskih filtera
        [TestMethod]
        [DataRow(true, false)]
        [DataRow(false, true)]
        [DataRow(true, true)]
        public async Task Index_DatumskiFilteri_VracaView(bool imaOd, bool imaDo)
        {
            PostaviUlogu("Administrator");

            DateTime? datumOd = imaOd ? DateTime.Today.AddDays(2) : null;
            DateTime? datumDo = imaDo ? DateTime.Today.AddDays(5) : null;

            var rezultat = await _kontroler.Index(datumOd, datumDo, null);

            Assert.IsInstanceOfType<ViewResult>(rezultat);

            var lista = (List<Termin>)((ViewResult)rezultat).Model!;

            Assert.AreEqual(0, lista.Count);
            Assert.IsTrue(_kontroler.ModelState.IsValid);

            Assert.AreEqual(datumOd?.ToString("yyyy-MM-dd"),
                _kontroler.ViewData["DatumOd"]);

            Assert.AreEqual(datumDo?.ToString("yyyy-MM-dd"),
                _kontroler.ViewData["DatumDo"]);
        }
        // White-box: pokrivenost iskaza, pokrivenost grana,
         // pokrivenost uslova, putanja P10
         // slucaj: dostupni termin ne odgovara trazenom sportu
        [TestMethod]
        public async Task Index_FilterSporta_VracaPraznuListu()
        {
            PostaviUlogu("Administrator");

            await DodajTermin(DateTime.Today.AddDays(2), 20, false, Sport.TENIS);

            var rezultat = await _kontroler.Index(null, null, Sport.FUDBAL);

            Assert.IsInstanceOfType<ViewResult>(rezultat);

            var lista = (List<Termin>)((ViewResult)rezultat).Model!;

            Assert.AreEqual(0, lista.Count);
            Assert.AreEqual(Sport.FUDBAL, _kontroler.ViewData["Sport"]);
        }

        // White-box: pokrivenost iskaza, pokrivenost grana,
        // pokrivenost petlji, pokrivenost toka podataka, putanje P11 i P12
        // slucaj: jedan slobodan odnosno zauzet termin
        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task Index_JedanTermin_RacunaStatistiku(bool rezervisan)
        {
            PostaviUlogu("Administrator");

            await DodajTermin(DateTime.Today.AddDays(2), 20, rezervisan);

            var rezultat = await _kontroler.Index(null, null, null);

            Assert.IsInstanceOfType<ViewResult>(rezultat);

            var lista = (List<Termin>)((ViewResult)rezultat).Model!;

            Assert.AreEqual(1, lista.Count);

            Assert.AreEqual(rezervisan ? 0 : 1,
                (int)_kontroler.ViewData["BrojSlobodnih"]!);

            Assert.AreEqual(rezervisan ? 1 : 0,
                (int)_kontroler.ViewData["BrojZauzetih"]!);

            Assert.AreEqual(20.0,
                (double)_kontroler.ViewData["ProsjecnaCijena"]!, 0.001);
        }
        // White-box: pokrivenost petlji, pokrivenost toka podataka,
        // putanja P13
        // slucaj: dva slobodna termina, dvije iteracije obje petlje
        [TestMethod]
        public async Task Index_DvaSlobodnaTermina_RacunaStatistiku()
        {
            PostaviUlogu("Administrator");

            await DodajTermin(DateTime.Today.AddDays(2), 10, false);
            await DodajTermin(DateTime.Today.AddDays(3), 30, false);

            var rezultat = await _kontroler.Index(null, null, null);

            Assert.IsInstanceOfType<ViewResult>(rezultat);

            var lista = (List<Termin>)((ViewResult)rezultat).Model!;

            Assert.AreEqual(2, lista.Count);
            Assert.AreEqual(2, (int)_kontroler.ViewData["BrojSlobodnih"]!);
            Assert.AreEqual(0, (int)_kontroler.ViewData["BrojZauzetih"]!);
            Assert.AreEqual(20.0,
                (double)_kontroler.ViewData["ProsjecnaCijena"]!, 0.001);
        }
        // White-box: MCDC, pokrivenost uslova i grana
        // slucaj: administrator ili radnik trazi termine u proslosti
        [TestMethod]
        [DataRow("Administrator")]
        [DataRow("Radnik")]
        public async Task Index_PrivilegovanaUlogaDatumUProslosti_VracaView(
            string uloga)
        {
            PostaviUlogu(uloga);

            var datumOd = DateTime.Today.AddDays(-2);

            var rezultat = await _kontroler.Index(datumOd, null, null);

            Assert.IsInstanceOfType<ViewResult>(rezultat);

            var lista = (List<Termin>)((ViewResult)rezultat).Model!;

            Assert.AreEqual(0, lista.Count);
            Assert.IsTrue(_kontroler.ModelState.IsValid);
        }
        // White-box: MCDC, pokrivenost uslova i grana
        // slucaj: obicni korisnik unosi pocetni ili zavrsni datum u buducnosti
        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public async Task Index_KorisnikDatumUBuducnosti_VracaView(bool pocetni)
        {
            PostaviUlogu("Korisnik");

            var datum = DateTime.Today.AddDays(2);

            DateTime? datumOd = pocetni ? datum : null;
            DateTime? datumDo = pocetni ? null : datum;

            var rezultat = await _kontroler.Index(datumOd, datumDo, null);

            Assert.IsInstanceOfType<ViewResult>(rezultat);

            var lista = (List<Termin>)((ViewResult)rezultat).Model!;

            Assert.AreEqual(0, lista.Count);
            Assert.IsTrue(_kontroler.ModelState.IsValid);
        }
        // White-box: pokrivenost grana, pokrivenost uslova, MCDC,
        // pokrivenost petlji, pokrivenost toka podataka
        // slucaj: filtriranje slobodnih i buducih termina prema ulozi(admin i radnik vide sve termine)
        [TestMethod]
        [DataRow("Administrator")]
        [DataRow("Radnik")]
        [DataRow("Korisnik")]
        public async Task Index_RazliciteUloge_FiltriraTermine(string uloga)
        {
            PostaviUlogu(uloga);

            int id1 = await DodajTermin(DateTime.Today.AddDays(2), 10, false);
            int id2 = await DodajTermin(DateTime.Today.AddDays(1), 20, true);
            int id3 = await DodajTermin(DateTime.Today.AddDays(-2), 30, false);
            int id4 = await DodajTermin(DateTime.Today.AddDays(-1), 40, true);
            int id5 = await DodajTermin(DateTime.Today.AddDays(3), 60, false);

            var rezultat = await _kontroler.Index(null, null, null);

            Assert.IsInstanceOfType<ViewResult>(rezultat);

            var lista = (List<Termin>)((ViewResult)rezultat).Model!;

            if (uloga == "Korisnik")
            {
                CollectionAssert.AreEqual(new[] { id1, id5 },
                    lista.Select(t => t.id).ToArray());

                Assert.AreEqual(2, (int)_kontroler.ViewData["BrojSlobodnih"]!);
                Assert.AreEqual(0, (int)_kontroler.ViewData["BrojZauzetih"]!);
                Assert.AreEqual(35.0,
                    (double)_kontroler.ViewData["ProsjecnaCijena"]!, 0.001);
            }
            else
            {
                CollectionAssert.AreEqual(new[] { id3, id4, id2, id1, id5 },
                    lista.Select(t => t.id).ToArray());

                Assert.AreEqual(3, (int)_kontroler.ViewData["BrojSlobodnih"]!);
                Assert.AreEqual(2, (int)_kontroler.ViewData["BrojZauzetih"]!);
                Assert.AreEqual(32.0,
                    (double)_kontroler.ViewData["ProsjecnaCijena"]!, 0.001);
            }
        }
        // White-box: pokrivenost iskaza, pokrivenost grana,
        // pokrivenost uslova, pokrivenost toka podataka
        // slucaj: istovremena primjena datumskih filtera i filtera sporta
        [TestMethod]
        public async Task Index_KombinovaniFilteri_VracaFiltriraneTermine()
        {
            PostaviUlogu("Administrator");

            int id1 = await DodajTermin(
                DateTime.Today.AddDays(4).AddHours(16), 30, true);

            int id2 = await DodajTermin(
                DateTime.Today.AddDays(2).AddHours(12), 10, false);

            await DodajTermin(DateTime.Today.AddDays(3), 50, false, Sport.TENIS);
            await DodajTermin(DateTime.Today.AddDays(1), 60, false);
            await DodajTermin(DateTime.Today.AddDays(5), 70, false);

            var rezultat = await _kontroler.Index(
                DateTime.Today.AddDays(2),
                DateTime.Today.AddDays(4),
                Sport.FUDBAL);

            Assert.IsInstanceOfType<ViewResult>(rezultat);

            var lista = (List<Termin>)((ViewResult)rezultat).Model!;

            CollectionAssert.AreEqual(new[] { id2, id1 },
                lista.Select(t => t.id).ToArray());

            Assert.AreEqual(1, (int)_kontroler.ViewData["BrojSlobodnih"]!);
            Assert.AreEqual(1, (int)_kontroler.ViewData["BrojZauzetih"]!);
            Assert.AreEqual(20.0,
                (double)_kontroler.ViewData["ProsjecnaCijena"]!, 0.001);
        }
        // pomocna metoda za postavljanje uloge korisnika
        private void PostaviUlogu(string uloga)
        {
            _kontroler.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(
                        new ClaimsIdentity(
                            new[] { new Claim(ClaimTypes.Role, uloga) },
                            "Test"))
                }
            };
        }
        // pomocna metoda za dodavanje termina u bazu
        private async Task<int> DodajTermin(DateTime datum, double cijena,
            bool rezervisan, Sport sport = Sport.FUDBAL)
        {
            var teren = new Teren
            {
                naziv = "Testni teren",
                sport = sport
            };

            _kontekst.Tereni.Add(teren);

            var termin = new Termin
            {
                datum = datum,
                cijena = cijena,
                rezervisan = rezervisan,
                Teren = teren
            };

            _kontekst.Termini.Add(termin);
            await _kontekst.SaveChangesAsync();
            _kontekst.ChangeTracker.Clear();

            return termin.id;
        }
        // CODE TUNING
        [TestMethod]
        [TestCategory("Benchmark")]
        public void PokreniMjerenjeIndex()
        {
            BenchmarkDotNet.Running.BenchmarkRunner
                .Run<TerminControllerIndexBenchmarks>();
        }
    }
}