using ESportskiCentar.Controllers;
using ESportskiCentar.Data;
using ESportskiCentar.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace ESportskiCentar.Tests
{
    [TestClass]
    public class PopustControllerEditTests
    {
        private const string GreskaProcenat = "procenat: Procenat mora biti između 1 i 100.";
        private const string GreskaBroj = "potrebanBrojRezervacija: Broj rezervacija mora biti veći od nule.";

        private KontekstSaIzuzetkom _kontekst = null!;
        private PopustController _kontroler = null!;

        // izvrsava se prije svakog testa, pa svaki test ima svoju bazu u ramu
        [TestInitialize]
        public void Setup()
        {
            var opcije = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _kontekst = new KontekstSaIzuzetkom(opcije);
            _kontroler = new PopustController(_kontekst)
            {
                TempData = new TempDataDictionary(new DefaultHttpContext(), new TestTempDataProvider())
            };
        }

        // brisanje resursa nakon svakog testa
        [TestCleanup]
        public void Cleanup()
        {
            _kontekst.Dispose();
        }

        // White-box: pokrivenost iskaza, pokrivenost grana, putanja P1
        // slucaj: id != popust.id
        [TestMethod]
        public async Task Edit_RazlicitId_VracaNotFound()
        {
            var popust = NapraviPopust(2, 3, 10);
            var rezultat = await _kontroler.Edit(1, popust);
            Assert.IsInstanceOfType<NotFoundResult>(rezultat);
        }

        // White-box: pokrivenost iskaza, pokrivenost grana, pokrivenost petlji, pokrivenost toka podataka (ukupnaUsteda),
        // pokrivenost uslova i MCDC, granicne vrijednosti
        // slucaj: ispravan unos, putanja P3
        [TestMethod]
        [DynamicData(nameof(IspravniUnosi))]
        public async Task Edit_IspravanUnos_RacunaUsteduIRedirektuje(int broj, double procenat, double usteda)
        {
            int id = await DodajPopust();
            var rezultat = await _kontroler.Edit(id, NapraviPopust(id, broj, procenat));
            Assert.IsInstanceOfType<RedirectToActionResult>(rezultat);
            Assert.AreEqual("Index", ((RedirectToActionResult)rezultat).ActionName);
            Assert.AreEqual(usteda, (double)_kontroler.TempData["ProsjecnaUsteda"], 0.001);
            var spaseni = await _kontekst.Popusti.AsNoTracking().SingleAsync(p => p.id == id);
            Assert.AreEqual(broj, spaseni.potrebanBrojRezervacija);
            Assert.AreEqual(procenat, spaseni.procenat, 0.001);
        }

        public static IEnumerable<object[]> IspravniUnosi => new[]
        {
            new object[] { 1, 10.0, 5.0 },    // 1 iteracija
            new object[] { 2, 20.0, 10.0 },   // 2 iteracije
            new object[] { 10, 100.0, 50.0 }, // vise iteracija, gornja granica procenta
            new object[] { 1, 1.0, 0.5 }      // donja granica procenta
        };

        // White-box: pokrivenost grana, pokrivenost uslova, MCDC, putanje P10 i P11, granicne vrijednosti
        // slucaj: procenat <= 0 ili procenat > 100
        [TestMethod]
        [DataRow(0.0)]
        [DataRow(-5.0)]
        [DataRow(100.01)]
        [DataRow(150.0)]
        public async Task Edit_ProcenatVanOpsega_VracaViewSaGreskom(double procenat)
        {
            var popust = NapraviPopust(1, 2, procenat);
            var rezultat = await _kontroler.Edit(1, popust);
            Assert.IsInstanceOfType<ViewResult>(rezultat);
            Assert.AreSame(popust, ((ViewResult)rezultat).Model);
            CollectionAssert.AreEqual(new[] { GreskaProcenat }, DajGreske());
        }

        // White-box: pokrivenost grana, pokrivenost iskaza, putanja P12, granicne vrijednosti
        // slucaj: potrebanBrojRezervacija <= 0
        [TestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        public async Task Edit_BrojRezervacijaNijePozitivan_VracaViewSaGreskom(int broj)
        {
            var popust = NapraviPopust(1, broj, 10);
            var rezultat = await _kontroler.Edit(1, popust);
            Assert.IsInstanceOfType<ViewResult>(rezultat);
            CollectionAssert.AreEqual(new[] { GreskaBroj }, DajGreske());
        }

        // White-box: pokrivenost petlji, pokrivenost toka podataka (greskeTekst)
        // slucaj: oba polja neispravna
        [TestMethod]
        public async Task Edit_ObaPoljaNeispravna_SpajaObjeGreske()
        {
            var popust = NapraviPopust(1, 0, 0);
            await _kontroler.Edit(1, popust);
            CollectionAssert.AreEquivalent(new[] { GreskaProcenat, GreskaBroj }, DajGreske());
        }

        // White-box: pokrivenost petlji, pokrivenost toka podataka (greskeTekst)
        // slucaj: jedno polje ima dvije greske
        [TestMethod]
        public async Task Edit_DvijeGreskeNaJednomPolju_SpajaObje()
        {
            _kontroler.ModelState.AddModelError("procenat", "Prva.");
            _kontroler.ModelState.AddModelError("procenat", "Druga.");
            await _kontroler.Edit(1, NapraviPopust(1, 2, 10));
            CollectionAssert.AreEqual(new[] { "procenat: Prva.", "procenat: Druga." }, DajGreske());
        }

        // White-box: pokrivenost grana, putanja P7
        // slucaj: jedan unos bez gresaka i jedan sa greskom
        [TestMethod]
        public async Task Edit_EntryBezGresaka_PreskaceGa()
        {
            _kontroler.ModelState.SetModelValue("potrebanBrojRezervacija", new ValueProviderResult("2"));
            _kontroler.ModelState.AddModelError("procenat", "Neispravan procenat.");
            await _kontroler.Edit(1, NapraviPopust(1, 2, 10));
            var tekst = (string)_kontroler.TempData["Greska"];
            StringAssert.Contains(tekst, "procenat: Neispravan procenat. | ");
            Assert.IsFalse(tekst.Contains("potrebanBrojRezervacija"));
        }

        // White-box: pokrivenost iskaza, pokrivenost grana, pokrivenost toka podataka (greskeTekst), putanja P9
        // slucaj: ModelState nevalidan zbog greške dodane izvan metode
        [TestMethod]
        public async Task Edit_ModelStateNevalidan_UpisujeGreskuUTempData()
        {
            var popust = NapraviPopust(1, 2, 10);
            _kontroler.ModelState.AddModelError("Naziv", "Naziv je obavezan.");
            var rezultat = await _kontroler.Edit(1, popust);
            Assert.IsInstanceOfType<ViewResult>(rezultat);
            Assert.AreSame(popust, ((ViewResult)rezultat).Model);
            Assert.AreEqual("Naziv: Naziv je obavezan. | ", _kontroler.TempData["Greska"]);
        }

        // White-box: pokrivenost iskaza, pokrivenost grana, putanja P4
        // slucaj: izuzetak DbUpdateConcurrencyException, popust ne postoji u bazi
        [TestMethod]
        public async Task Edit_KonkurentnaIzmjenaIPopustNePostoji_VracaNotFound()
        {
            _kontekst.BaciIzuzetak = true;
            var rezultat = await _kontroler.Edit(999, NapraviPopust(999, 1, 10));
            Assert.IsInstanceOfType<NotFoundResult>(rezultat);
        }

        // White-box: pokrivenost iskaza, pokrivenost grana, putanja P5
        // slucaj: izuzetak DbUpdateConcurrencyException, popust postoji u bazi
        [TestMethod]
        public async Task Edit_KonkurentnaIzmjenaIPopustPostoji_BacaIzuzetak()
        {
            int id = await DodajPopust();
            _kontekst.BaciIzuzetak = true;
            await Assert.ThrowsExactlyAsync<DbUpdateConcurrencyException>(() => _kontroler.Edit(id, NapraviPopust(id, 1, 30)));
        }

        // pomocna metoda za kreiranje objekta popusta
        private static Popust NapraviPopust(int id, int broj, double procenat)
        {
            return new Popust { id = id, potrebanBrojRezervacija = broj, procenat = procenat };
        }

        // pomocna metoda za dodavanje početnog popusta u bazu
        private async Task<int> DodajPopust()
        {
            var popust = new Popust { potrebanBrojRezervacija = 5, procenat = 10 };
            _kontekst.Popusti.Add(popust);
            await _kontekst.SaveChangesAsync();
            _kontekst.ChangeTracker.Clear();
            return popust.id;
        }

        // pomocna metoda koja razdvaja greske iz TempData u niz stringova
        private string[] DajGreske() {
            return ((string)_kontroler.TempData["Greska"]).Split(" | ", StringSplitOptions.RemoveEmptyEntries);
        }

        // zamjena za TempData provajder
        private class TestTempDataProvider : ITempDataProvider
        {
            public IDictionary<string, object> LoadTempData(HttpContext context) =>
                new Dictionary<string, object>();
            public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
        }

        // zamjenska klasa konteksta koja simulira izuzetak iz baze
        private class KontekstSaIzuzetkom : ApplicationDbContext
        {
            public bool BaciIzuzetak { get; set; }
            public KontekstSaIzuzetkom(DbContextOptions<ApplicationDbContext> opcije) : base(opcije) { }
            public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            {
                if (BaciIzuzetak)
                    throw new DbUpdateConcurrencyException("Simulirana konkurentna izmjena.");
                return base.SaveChangesAsync(cancellationToken);
            }
        }
        // CODE TUNING
        [TestMethod]
        public void PokreniMjerenje()
        {
            BenchmarkDotNet.Running.BenchmarkRunner.Run<PopustControllerBenchmarks>();
        }
    }
}