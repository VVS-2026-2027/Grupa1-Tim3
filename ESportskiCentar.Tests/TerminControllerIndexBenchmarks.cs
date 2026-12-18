using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ESportskiCentar.Controllers;
using ESportskiCentar.Models;
using ESportskiCentar.Data;
using System.Security.Claims;

[MemoryDiagnoser]
public class TerminControllerIndexBenchmarks
{
    private ApplicationDbContext _context = null!;
    private TerminController _kontroler = null!;

    [GlobalSetup]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);

        var teren = new Teren
        {
            naziv = "Benchmark teren",
            sport = Sport.FUDBAL
        };

        _context.Tereni.Add(teren);

        var datum = DateTime.Today.AddDays(1);

        for (int i = 0; i < 1000; i++)
        {
            _context.Termini.Add(new Termin
            {
                datum = datum.AddMinutes(i),
                cijena = 10 + i % 50,
                rezervisan = i % 2 == 0,
                Teren = teren
            });
        }

        _context.SaveChanges();
        _context.ChangeTracker.Clear();

        _kontroler = new TerminController(_context)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(
                        new ClaimsIdentity(
                            new[] { new Claim(ClaimTypes.Role, "Radnik") },
                            "Benchmark"))
                }
            }
        };
    }

    [Benchmark(Baseline = true)]
    public async Task Index()
    {
        _context.ChangeTracker.Clear();
        _kontroler.ModelState.Clear();
        _kontroler.ViewData.Clear();

        await _kontroler.Index(null, null, null);
    }
    [Benchmark]
    public async Task Index1()
    {
        _context.ChangeTracker.Clear();
        _kontroler.ModelState.Clear();
        _kontroler.ViewData.Clear();

        await _kontroler.Index1(null, null, null);
    }
    [Benchmark]
    public async Task Index2()
    {
        _context.ChangeTracker.Clear();
        _kontroler.ModelState.Clear();
        _kontroler.ViewData.Clear();

        await _kontroler.Index2(null, null, null);
    }
    [Benchmark]
    public async Task Index3()
    {
        _context.ChangeTracker.Clear();
        _kontroler.ModelState.Clear();
        _kontroler.ViewData.Clear();

        await _kontroler.Index3(null, null, null);
    }
    [GlobalCleanup]
    public void Cleanup()
    {
        _context.Dispose();
    }
}