using ESportskiCentar.Data;
using ESportskiCentar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESportskiCentar.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class PopustController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PopustController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Popust
        public async Task<IActionResult> Index()
        {
            return View(await _context.Popusti.ToListAsync());
        }

        // GET: Popust/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var popust = await _context.Popusti
                .FirstOrDefaultAsync(m => m.id == id);
            if (popust == null)
            {
                return NotFound();
            }

            return View(popust);
        }

        // GET: Popust/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Popust/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,potrebanBrojRezervacija,procenat")] Popust popust)
        {
            if (ModelState.IsValid)
            {
                _context.Add(popust);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var greske = ModelState
                    .Where(x => x.Value.Errors.Any())
                    .Select(x => $"{x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}");
                TempData["Greska"] = string.Join(" | ", greske);
            }
            return View(popust);
        }

        // GET: Popust/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var popust = await _context.Popusti.FindAsync(id);
            if (popust == null)
            {
                return NotFound();
            }
            return View(popust);
        }

        // POST: Popust/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,potrebanBrojRezervacija,procenat")] Popust popust)
        {
            if (id != popust.id)
            {
                return NotFound();
            }
            if (popust.procenat <= 0 || popust.procenat > 100)
            {
                ModelState.AddModelError("procenat", "Procenat mora biti između 1 i 100.");
            }
            if (popust.potrebanBrojRezervacija <= 0)
            {
                ModelState.AddModelError("potrebanBrojRezervacija", "Broj rezervacija mora biti veći od nule.");
            }
            if (ModelState.IsValid)
            {
                try
                {
                    double baznaCijena = 50.0;
                    double ukupnaUsteda = 0;

                    for (int i = 1; i <= popust.potrebanBrojRezervacija; i++)
                    {
                        ukupnaUsteda += baznaCijena * (popust.procenat / 100.0);
                    }
                    TempData["ProsjecnaUsteda"] = Math.Round(ukupnaUsteda / popust.potrebanBrojRezervacija, 2);
                    _context.Update(popust);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PopustExists(popust.id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            else
            {
                string greskeTekst = "";
                foreach (var entry in ModelState)
                {
                    if (entry.Value != null && entry.Value.Errors.Any())
                    {
                        foreach (var error in entry.Value.Errors)
                        {
                            greskeTekst += entry.Key + ": " + error.ErrorMessage + " | ";
                        }
                    }
                }
                TempData["Greska"] = greskeTekst;
            }

            return View(popust);
        }
        // CODE TUNING: FAZA 1 - StringBuilder umjesto konkatenacije stringova (+=)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit1(int id, [Bind("id,potrebanBrojRezervacija,procenat")] Popust popust)
        {
            if (id != popust.id)
            {
                return NotFound();
            }
            if (popust.procenat <= 0 || popust.procenat > 100)
            {
                ModelState.AddModelError("procenat", "Procenat mora biti između 1 i 100.");
            }
            if (popust.potrebanBrojRezervacija <= 0)
            {
                ModelState.AddModelError("potrebanBrojRezervacija", "Broj rezervacija mora biti veći od nule.");
            }
            if (ModelState.IsValid)
            {
                try
                {
                    double baznaCijena = 50.0;
                    double ukupnaUsteda = 0;

                    for (int i = 1; i <= popust.potrebanBrojRezervacija; i++)
                    {
                        ukupnaUsteda += baznaCijena * (popust.procenat / 100.0);
                    }
                    TempData["ProsjecnaUsteda"] = Math.Round(ukupnaUsteda / popust.potrebanBrojRezervacija, 2);
                    _context.Update(popust);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PopustExists(popust.id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var greske = new StringBuilder();
                foreach (var entry in ModelState)
                {
                    if (entry.Value.Errors.Count > 0)
                    {
                        foreach (var error in entry.Value.Errors)
                        {
                            greske.Append(entry.Key)
                                    .Append(": ")
                                    .Append(error.ErrorMessage)
                                    .Append(" | ");
                        }
                    }
                }
                TempData["Greska"] = greske.ToString();
            }

            return View(popust);
        }
        // CODE TUNING: FAZA 2 - Tuning petlji: Minimiziranje rada unutar petlje
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit2(int id, [Bind("id,potrebanBrojRezervacija,procenat")] Popust popust)
        {
            if (id != popust.id)
            {
                return NotFound();
            }
            if (popust.procenat <= 0 || popust.procenat > 100)
            {
                ModelState.AddModelError("procenat", "Procenat mora biti između 1 i 100.");
            }
            if (popust.potrebanBrojRezervacija <= 0)
            {
                ModelState.AddModelError("potrebanBrojRezervacija", "Broj rezervacija mora biti veći od nule.");
            }
            if (ModelState.IsValid)
            {
                try
                {
                    double baznaCijena = 50.0;
                    double ustedaPoRezervaciji = baznaCijena * (popust.procenat / 100.0);
                    double ukupnaUsteda = 0;

                    for (int i = 1; i <= popust.potrebanBrojRezervacija; i++)
                    {
                        ukupnaUsteda += ustedaPoRezervaciji;
                    }
                    TempData["ProsjecnaUsteda"] = Math.Round(ukupnaUsteda / popust.potrebanBrojRezervacija, 2);
                    _context.Update(popust);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PopustExists(popust.id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var greske = new StringBuilder();
                foreach (var entry in ModelState)
                {
                    if (entry.Value.Errors.Count > 0)
                    {
                        foreach (var error in entry.Value.Errors)
                        {
                            greske.Append(entry.Key)
                                  .Append(": ")
                                  .Append(error.ErrorMessage)
                                  .Append(" | ");
                        }
                    }
                }
                TempData["Greska"] = greske.ToString();
            }

            return View(popust);
        }

        // CODE TUNING: FAZA 3 - Inicijalizacija za vrijeme kompilacije
        private const double BAZNA_CIJENA = 50.0;

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit3(int id, [Bind("id,potrebanBrojRezervacija,procenat")] Popust popust)
        {
            if (id != popust.id)
            {
                return NotFound();
            }

            if (popust.procenat <= 0 || popust.procenat > 100)
            {
                ModelState.AddModelError("procenat", "Procenat mora biti između 1 i 100.");
            }

            if (popust.potrebanBrojRezervacija <= 0)
            {
                ModelState.AddModelError("potrebanBrojRezervacija", "Broj rezervacija mora biti veći od nule.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    double ustedaPoRezervaciji = BAZNA_CIJENA * (popust.procenat / 100.0);

                    double ukupnaUsteda = 0;

                    for (int i = 1; i <= popust.potrebanBrojRezervacija; i++)
                    {
                        ukupnaUsteda += ustedaPoRezervaciji;
                    }

                    TempData["ProsjecnaUsteda"] = Math.Round(
                        ukupnaUsteda / popust.potrebanBrojRezervacija, 2);

                    _context.Update(popust);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PopustExists(popust.id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }
            else
            {
                var greske = new StringBuilder();

                foreach (var entry in ModelState)
                {
                    if (entry.Value.Errors.Count > 0)
                    {
                        foreach (var error in entry.Value.Errors)
                        {
                            greske.Append(entry.Key)
                                  .Append(": ")
                                  .Append(error.ErrorMessage)
                                  .Append(" | ");
                        }
                    }
                }

                TempData["Greska"] = greske.ToString();
            }

            return View(popust);
        }

        // GET: Popust/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var popust = await _context.Popusti
                .FirstOrDefaultAsync(m => m.id == id);
            if (popust == null)
            {
                return NotFound();
            }

            return View(popust);
        }
        // CODE TUNING: FAZA 4 - Tuning izraza: Redukcija jacine operacija (eliminacija petlje)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit4(int id, [Bind("id,potrebanBrojRezervacija,procenat")] Popust popust)
        {
            if (id != popust.id)
            {
                return NotFound();
            }

            if (popust.procenat <= 0 || popust.procenat > 100)
            {
                ModelState.AddModelError("procenat", "Procenat mora biti između 1 i 100.");
            }

            if (popust.potrebanBrojRezervacija <= 0)
            {
                ModelState.AddModelError("potrebanBrojRezervacija", "Broj rezervacija mora biti veći od nule.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // umjesto sabiranja u for petlji i dijeljenja sa brojem rezervacija, primjenjen je samo matematicki izraz
                    double prosjecnaUsteda = BAZNA_CIJENA * (popust.procenat / 100.0);
                    TempData["ProsjecnaUsteda"] = Math.Round(prosjecnaUsteda, 2);

                    _context.Update(popust);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PopustExists(popust.id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }
            else
            {
                var greske = new StringBuilder();

                foreach (var entry in ModelState)
                {
                    if (entry.Value.Errors.Count > 0)
                    {
                        foreach (var error in entry.Value.Errors)
                        {
                            greske.Append(entry.Key)
                                  .Append(": ")
                                  .Append(error.ErrorMessage)
                                  .Append(" | ");
                        }
                    }
                }

                TempData["Greska"] = greske.ToString();
            }

            return View(popust);
        }
        // REFAKTORING: Zamjena magičnih brojeva imenovanim konstantama
        private const double BAZNA_CIJENA_REFACTOR = 50.0;
        private const double MIN_PROCENAT = 0;
        private const double MAX_PROCENAT = 100;
        private const double DIJELITELJ_SA_STO = 100.0;

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRefactored(int id, [Bind("id,potrebanBrojRezervacija,procenat")] Popust popust)
        {
            if (id != popust.id)
                return NotFound();
            // REFAKTORING: Izdvojiti metodu
            ValidirajPopust(popust);
            // REFAKTORING: Napustiti  metodu čim je poznat rezultat umjesto dodjeljivanja povratne vrijednosti
            // unutar ugniježđenih if-then-else iskaza
            if (!ModelState.IsValid)
            {
                // REFAKTORING: Izdvojiti metodu
                TempData["Greska"] = FormatirajGreske();
                return View(popust);
            }
            try
            {
                // REFAKTORING: Izdvojiti metodu
                TempData["ProsjecnaUsteda"] = IzracunajProsjecnuUstedu(popust.procenat);
                _context.Update(popust);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PopustExists(popust.id))
                    return NotFound();
                throw;
            }
        }
        // REFAKTORING je radjen ne gledajuci da li model vec posjeduje validaciju (validacije su dodane kako bi se povecala kompleksnost metode)
        // pa nisam izbacivao ovu validaciju kod refaktoringa
        private void ValidirajPopust(Popust popust)
        {
            if (popust.procenat <= MIN_PROCENAT || popust.procenat > MAX_PROCENAT)
                ModelState.AddModelError("procenat", "Procenat mora biti između 1 i 100.");

            if (popust.potrebanBrojRezervacija <= 0)
                ModelState.AddModelError("potrebanBrojRezervacija", "Broj rezervacija mora biti veći od nule.");
        }
        private double IzracunajProsjecnuUstedu(double procenat)
        {
            return Math.Round(BAZNA_CIJENA_REFACTOR * (procenat / DIJELITELJ_SA_STO), 2);
        }
        // REFAKTORING: Zamijeniti kompleksni algoritam jednostavnim
        private string FormatirajGreske()
        {
            var greske = ModelState
                .Where(e => e.Value.Errors.Count > 0)
                .SelectMany(e => e.Value.Errors.Select(err => $"{e.Key}: {err.ErrorMessage}"));

            return string.Join(" | ", greske);
        }
        // POST: Popust/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var popust = await _context.Popusti.FindAsync(id);
            if (popust != null)
            {
                _context.Popusti.Remove(popust);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PopustExists(int id)
        {
            return _context.Popusti.Any(e => e.id == id);
        }
    }
}
