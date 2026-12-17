using BenchmarkDotNet.Attributes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using ESportskiCentar.Controllers;
using ESportskiCentar.Models;
using ESportskiCentar.Data;

[MemoryDiagnoser]
public class PopustControllerBenchmarks
{
    private ApplicationDbContext _context;
    private PopustController _kontroler;
    private Popust _validanPopust;

    [GlobalSetup]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "BenchmarkDb")
            .Options;
        _context = new ApplicationDbContext(options);

        if (!_context.Popusti.Any(p => p.id == 1))
        {
            _context.Popusti.Add(new Popust { id = 1, potrebanBrojRezervacija = 100, procenat = 25 });
            _context.SaveChanges();
        }
        _context.ChangeTracker.Clear();

        _kontroler = new PopustController(_context)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new BenchmarkTempDataProvider())
        };
        _validanPopust = new Popust { id = 1, potrebanBrojRezervacija = 100, procenat = 25 };
    }

    [Benchmark(Baseline = true)]
    public async Task Edit()
    {
        _context.ChangeTracker.Clear();
        _kontroler.ModelState.Clear();
        await _kontroler.Edit(1, _validanPopust);
    }
    [Benchmark]
    public async Task Edit1()
    {
        _context.ChangeTracker.Clear();
        _kontroler.ModelState.Clear();
        await _kontroler.Edit1(1, _validanPopust);
    }
    [Benchmark]
    public async Task Edit2()
    {
        _context.ChangeTracker.Clear();
        _kontroler.ModelState.Clear();
        await _kontroler.Edit2(1, _validanPopust);
    }
    [Benchmark]
    public async Task Edit3()
    {
        _context.ChangeTracker.Clear();
        _kontroler.ModelState.Clear();
        await _kontroler.Edit3(1, _validanPopust);
    }
    [Benchmark]
    public async Task Edit4()
    {
        _context.ChangeTracker.Clear();
        _kontroler.ModelState.Clear();
        await _kontroler.Edit4(1, _validanPopust);
    }
    private class BenchmarkTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}