using ESportskiCentar.Data;
using ESportskiCentar.Helpers;
using ESportskiCentar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ESportskiCentar.Controllers
{
    [Authorize]
    public class TerminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TerminController(ApplicationDbContext context)
        {
            _context = context;
        }
        // CODE TUNING: FAZA 0 - Baseline
        public async Task<IActionResult> Index(DateTime? datumOd, DateTime? datumDo, Sport? sport)
        {
            if (datumOd.HasValue && datumDo.HasValue && datumDo < datumOd)
            {
                ModelState.AddModelError(string.Empty, "Datum kraja ne može biti prije datuma početka!");
                return View(new List<Termin>());
            }

            if (!User.IsInRole("Administrator") && !User.IsInRole("Radnik") && (datumOd <  VrijemeHelper.SadaLokalno() || datumDo < VrijemeHelper.SadaLokalno()))
            {
                ModelState.AddModelError(string.Empty, "Ne možete tražiti termine u prošlosti!");
                return View(new List<Termin>());
            }

            var termini = _context.Termini
                .Include(t => t.Teren)
                .AsQueryable();

            if (!User.IsInRole("Administrator") && !User.IsInRole("Radnik"))
            {
                termini = termini.Where(t => !t.rezervisan && t.datum > VrijemeHelper.SadaLokalno());
            }

            if (datumOd.HasValue)
                termini = termini.Where(t => t.datum.Date >= datumOd.Value.Date);

            if (datumDo.HasValue)
                termini = termini.Where(t => t.datum.Date <= datumDo.Value.Date);

            if (sport.HasValue)
                termini = termini.Where(t => t.Teren.sport == sport.Value);

            ViewBag.DatumOd = datumOd?.ToString("yyyy-MM-dd");
            ViewBag.DatumDo = datumDo?.ToString("yyyy-MM-dd");
            ViewBag.Sport = sport;
            var lista = await termini.OrderBy(t => t.datum).ToListAsync();

            int brojSlobodnih = 0;
            int brojZauzetih = 0;

            foreach (var termin in lista)
            {
                if (termin.rezervisan)
                    brojZauzetih++;
                else
                    brojSlobodnih++;
            }

            double ukupnaCijena = 0;

            foreach (var termin in lista)
            {
                ukupnaCijena += termin.cijena;
            }

            double? prosjecnaCijena = null;

            if (lista.Count > 0)
            {
                prosjecnaCijena = ukupnaCijena / lista.Count;
            }

            ViewBag.BrojSlobodnih = brojSlobodnih;
            ViewBag.BrojZauzetih = brojZauzetih;
            ViewBag.ProsjecnaCijena = prosjecnaCijena;

            return View(lista);
        }
        // CODE TUNING: FAZA 1 - Tuning petlji: Jamming
        public async Task<IActionResult> Index1(DateTime? datumOd, DateTime? datumDo, Sport? sport)
        {
            if (datumOd.HasValue && datumDo.HasValue && datumDo < datumOd)
            {
                ModelState.AddModelError(string.Empty, "Datum kraja ne može biti prije datuma početka!");
                return View(new List<Termin>());
            }

            if (!User.IsInRole("Administrator") && !User.IsInRole("Radnik") && (datumOd < VrijemeHelper.SadaLokalno() || datumDo < VrijemeHelper.SadaLokalno()))
            {
                ModelState.AddModelError(string.Empty, "Ne možete tražiti termine u prošlosti!");
                return View(new List<Termin>());
            }

            var termini = _context.Termini
                .Include(t => t.Teren)
                .AsQueryable();

            if (!User.IsInRole("Administrator") && !User.IsInRole("Radnik"))
            {
                termini = termini.Where(t => !t.rezervisan && t.datum > VrijemeHelper.SadaLokalno());
            }

            if (datumOd.HasValue)
                termini = termini.Where(t => t.datum.Date >= datumOd.Value.Date);

            if (datumDo.HasValue)
                termini = termini.Where(t => t.datum.Date <= datumDo.Value.Date);

            if (sport.HasValue)
                termini = termini.Where(t => t.Teren.sport == sport.Value);

            ViewBag.DatumOd = datumOd?.ToString("yyyy-MM-dd");
            ViewBag.DatumDo = datumDo?.ToString("yyyy-MM-dd");
            ViewBag.Sport = sport;
            var lista = await termini.OrderBy(t => t.datum).ToListAsync();

            int brojSlobodnih = 0;
            int brojZauzetih = 0;

        

            double ukupnaCijena = 0;

            foreach (var termin in lista)
            {
                if (termin.rezervisan)
                    brojZauzetih++;
                else
                    brojSlobodnih++;
                ukupnaCijena += termin.cijena;
            }

            double? prosjecnaCijena = null;

            if (lista.Count > 0)
            {
                prosjecnaCijena = ukupnaCijena / lista.Count;
            }

            ViewBag.BrojSlobodnih = brojSlobodnih;
            ViewBag.BrojZauzetih = brojZauzetih;
            ViewBag.ProsjecnaCijena = prosjecnaCijena;

            return View(lista);
        }
        // CODE TUNING: FAZA 2 - Tuning izraza: Eliminacija dijelova izraza
        public async Task<IActionResult> Index2(DateTime? datumOd, DateTime? datumDo, Sport? sport)
        {
            if (datumOd.HasValue && datumDo.HasValue && datumDo < datumOd)
            {
                ModelState.AddModelError(string.Empty, "Datum kraja ne može biti prije datuma početka!");
                return View(new List<Termin>());
            }
            bool uloga = !User.IsInRole("Administrator") && !User.IsInRole("Radnik");
            if( uloga && (datumOd < VrijemeHelper.SadaLokalno() || datumDo < VrijemeHelper.SadaLokalno()))
            {
                ModelState.AddModelError(string.Empty, "Ne možete tražiti termine u prošlosti!");
                return View(new List<Termin>());
            }

            var termini = _context.Termini
                .Include(t => t.Teren)
                .AsQueryable();

            if (uloga)
            {
                termini = termini.Where(t => !t.rezervisan && t.datum > VrijemeHelper.SadaLokalno());
            }

            if (datumOd.HasValue)
                termini = termini.Where(t => t.datum.Date >= datumOd.Value.Date);

            if (datumDo.HasValue)
                termini = termini.Where(t => t.datum.Date <= datumDo.Value.Date);

            if (sport.HasValue)
                termini = termini.Where(t => t.Teren.sport == sport.Value);

            ViewBag.DatumOd = datumOd?.ToString("yyyy-MM-dd");
            ViewBag.DatumDo = datumDo?.ToString("yyyy-MM-dd");
            ViewBag.Sport = sport;
            var lista = await termini.OrderBy(t => t.datum).ToListAsync();

            int brojSlobodnih = 0;
            int brojZauzetih = 0;



            double ukupnaCijena = 0;

            foreach (var termin in lista)
            {
                if (termin.rezervisan)
                    brojZauzetih++;
                else
                    brojSlobodnih++;
                ukupnaCijena += termin.cijena;
            }

            double? prosjecnaCijena = null;

            if (lista.Count > 0)
            {
                prosjecnaCijena = ukupnaCijena / lista.Count;
            }

            ViewBag.BrojSlobodnih = brojSlobodnih;
            ViewBag.BrojZauzetih = brojZauzetih;
            ViewBag.ProsjecnaCijena = prosjecnaCijena;

            return View(lista);
        }
        // CODE TUNING: FAZA 3 - Tuning petlji: Minimiziranje rada unutar petlje
        public async Task<IActionResult> Index3(DateTime? datumOd, DateTime? datumDo, Sport? sport)
        {
            if (datumOd.HasValue && datumDo.HasValue && datumDo < datumOd)
            {
                ModelState.AddModelError(string.Empty, "Datum kraja ne može biti prije datuma početka!");
                return View(new List<Termin>());
            }
            bool uloga = !User.IsInRole("Administrator") && !User.IsInRole("Radnik");
            if (uloga && (datumOd < VrijemeHelper.SadaLokalno() || datumDo < VrijemeHelper.SadaLokalno()))
            {
                ModelState.AddModelError(string.Empty, "Ne možete tražiti termine u prošlosti!");
                return View(new List<Termin>());
            }

            var termini = _context.Termini
                .Include(t => t.Teren)
                .AsQueryable();

            if (uloga)
            {
                termini = termini.Where(t => !t.rezervisan && t.datum > VrijemeHelper.SadaLokalno());
            }

            if (datumOd.HasValue)
                termini = termini.Where(t => t.datum.Date >= datumOd.Value.Date);

            if (datumDo.HasValue)
                termini = termini.Where(t => t.datum.Date <= datumDo.Value.Date);

            if (sport.HasValue)
                termini = termini.Where(t => t.Teren.sport == sport.Value);

            ViewBag.DatumOd = datumOd?.ToString("yyyy-MM-dd");
            ViewBag.DatumDo = datumDo?.ToString("yyyy-MM-dd");
            ViewBag.Sport = sport;
            var lista = await termini.OrderBy(t => t.datum).ToListAsync();

            int brojSlobodnih = 0;
            int brojZauzetih = 0;



            double ukupnaCijena = 0;

            foreach (var termin in lista)
            {
                if (termin.rezervisan)
                    brojZauzetih++;
             
                ukupnaCijena += termin.cijena;
            }
            brojSlobodnih = lista.Count - brojZauzetih;
            double? prosjecnaCijena = null;

            if (lista.Count > 0)
            {
                prosjecnaCijena = ukupnaCijena / lista.Count;
            }

            ViewBag.BrojSlobodnih = brojSlobodnih;
            ViewBag.BrojZauzetih = brojZauzetih;
            ViewBag.ProsjecnaCijena = prosjecnaCijena;

            return View(lista);
        }
        // REFAKTORING: Finalna verzija metode nakon Code Tuninga
        public async Task<IActionResult> IndexRefaktorisani(DateTime? datumOd, DateTime? datumDo, Sport? sport)
        {
            if (datumOd.HasValue && datumDo.HasValue && datumDo < datumOd)
            {
                return VratiGresku("Datum kraja ne može biti prije datuma početka!");
            }
            // REFAKTORING: Rename a variable with a clearer or more informative name
            bool obicniKorisnik = JeObicniKorisnik();

            if (obicniKorisnik && (datumOd < VrijemeHelper.SadaLokalno()
                               || datumDo < VrijemeHelper.SadaLokalno()))
            {
                return VratiGresku("Ne možete tražiti termine u prošlosti!");
            }

            var terminiUpit = FiltrirajTermine(
       datumOd, datumDo, sport, obicniKorisnik);

            ViewBag.DatumOd = datumOd?.ToString("yyyy-MM-dd");
            ViewBag.DatumDo = datumDo?.ToString("yyyy-MM-dd");
            ViewBag.Sport = sport;
            var filtriraniTermini = await terminiUpit.OrderBy(t => t.datum).ToListAsync();


            PostaviStatistiku(filtriraniTermini);

            return View(filtriraniTermini);
        }
        // REFAKTORING: Extract a routine
        private IQueryable<Termin> FiltrirajTermine(
    DateTime? datumOd, DateTime? datumDo,
    Sport? sport, bool obicniKorisnik)
        {
            var terminiUpit = _context.Termini
                .Include(t => t.Teren)
                .AsQueryable();

            if (obicniKorisnik)
                terminiUpit = terminiUpit.Where(t => !t.rezervisan
                    && t.datum > VrijemeHelper.SadaLokalno());

            if (datumOd.HasValue)
                terminiUpit = terminiUpit.Where(t => t.datum.Date >= datumOd.Value.Date);

            if (datumDo.HasValue)
                terminiUpit = terminiUpit.Where(t => t.datum.Date <= datumDo.Value.Date);

            if (sport.HasValue)
                terminiUpit = terminiUpit.Where(t => t.Teren.sport == sport.Value);

            return terminiUpit;
        }
        private void PostaviStatistiku(List<Termin> lista)
        {
            int brojZauzetih = 0;
            double ukupnaCijena = 0;

            foreach (var termin in lista)
            {
                if (termin.rezervisan)
                    brojZauzetih++;

                ukupnaCijena += termin.cijena;
            }

            int brojSlobodnih = lista.Count - brojZauzetih;

            double? prosjecnaCijena = null;

            if (lista.Count > 0)
            {
                prosjecnaCijena = ukupnaCijena / lista.Count;
            }

            ViewBag.BrojSlobodnih = brojSlobodnih;
            ViewBag.BrojZauzetih = brojZauzetih;
            ViewBag.ProsjecnaCijena = prosjecnaCijena;
        }
        // REFAKTORING: Move a complex boolean expression into a well-named boolean function
        private bool JeObicniKorisnik()
        {
            return !User.IsInRole("Administrator")
                   && !User.IsInRole("Radnik");

        }
        // REFAKTORING: Extract a routine
        private IActionResult VratiGresku(string poruka)
        {
            ModelState.AddModelError(string.Empty, poruka);
            return View(new List<Termin>());
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var termin = await _context.Termini
                .Include(t => t.Teren)
                .FirstOrDefaultAsync(t => t.id == id);

            if (termin == null)
                return NotFound();

            if (User.IsInRole("Administrator") || User.IsInRole("Radnik"))
            {
                var rezervacija = await _context.Rezervacije
                    .Include(r => r.Korisnik)
                    .FirstOrDefaultAsync(r => r.terminID == termin.id);

                ViewBag.EmailKorisnika = rezervacija?.Korisnik?.Email;
            }

            return View(termin);
        }

        [Authorize(Roles = "Administrator,Radnik")]
        public IActionResult Create()
        {
            ViewData["terenID"] = new SelectList(_context.Tereni, "id", "naziv");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Radnik")]
        public async Task<IActionResult> Create([Bind("datum,cijena,terenID")] Termin termin)
        {
            // FIX 1: Postavi rezervisan prije validacije pa ukloni iz ModelState
            termin.rezervisan = false;
            ModelState.Remove("rezervisan");

            bool postojiTermin = await _context.Termini.AnyAsync(t =>
                t.terenID == termin.terenID && t.datum == termin.datum);

            if (postojiTermin)
            {
                ModelState.AddModelError("", "Termin za ovaj teren i vrijeme već postoji.");
            }

            if (!ModelState.IsValid)
            {
                var greske = ModelState
                    .Where(x => x.Value.Errors.Any())
                    .Select(x => $"{x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}");

                TempData["Greska"] = string.Join(" | ", greske);

                ViewData["terenID"] = new SelectList(_context.Tereni, "id", "naziv", termin.terenID);
                return View(termin);
            }

            _context.Termini.Add(termin);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrator,Radnik")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var termin = await _context.Termini.FindAsync(id);

            if (termin == null)
                return NotFound();

            if (termin.rezervisan)
            {
                TempData["Greska"] = "Ne možete uređivati termin koji je već rezervisan.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["terenID"] = new SelectList(_context.Tereni, "id", "naziv", termin.terenID);
            return View(termin);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Radnik")]
        public async Task<IActionResult> Edit(int id, [Bind("id,datum,cijena,terenID")] Termin termin)
        {
            if (id != termin.id)
                return NotFound();

            var postojeciTermin = await _context.Termini.AsNoTracking()
                .FirstOrDefaultAsync(t => t.id == id);

            if (postojeciTermin == null)
                return NotFound();

            if (postojeciTermin.rezervisan)
            {
                TempData["Greska"] = "Ne možete uređivati termin koji je već rezervisan.";
                return RedirectToAction(nameof(Index));
            }

            // FIX: Isto kao u Create
            termin.rezervisan = false;
            ModelState.Remove("rezervisan");

            
            if (!ModelState.IsValid)
            {
                ViewData["terenID"] = new SelectList(_context.Tereni, "id", "naziv", termin.terenID);
                return View(termin);
            }

            _context.Update(termin);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Administrator,Radnik")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var termin = await _context.Termini
                .Include(t => t.Teren)
                .FirstOrDefaultAsync(t => t.id == id);

            if (termin == null)
                return NotFound();

            return View(termin);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator,Radnik")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var termin = await _context.Termini.FindAsync(id);

            if (termin == null)
                return NotFound();

            if (termin.rezervisan)
            {
                ModelState.AddModelError("", "Ne možete obrisati rezervisan termin.");

                termin = await _context.Termini
                    .Include(t => t.Teren)
                    .FirstOrDefaultAsync(t => t.id == id);

                return View("Delete", termin);
            }

            _context.Termini.Remove(termin);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}