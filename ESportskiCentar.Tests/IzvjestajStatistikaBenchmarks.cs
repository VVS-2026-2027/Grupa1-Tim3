using BenchmarkDotNet.Attributes;
using ESportskiCentar.Helpers;
using ESportskiCentar.Models;

namespace ESportskiCentar.Tests
{
    [MemoryDiagnoser]
    public class IzvjestajStatistikaBenchmarks
    {
        private List<Rezervacija> _rezervacije = null!;
        private readonly DateTime _od = new DateTime(2026, 3, 1);
        private readonly DateTime _do = new DateTime(2026, 9, 30);

        [GlobalSetup]
        public void Setup()
        {
            var rnd = new Random(12345);
            var tereni = Enum.GetValues<Sport>()
                .Select((s, i) => new Teren { id = i + 1, naziv = "Teren " + (i + 1), sport = s }).ToArray();
            var pocetak = new DateTime(2026, 1, 1);
            _rezervacije = new List<Rezervacija>(200);
            for (int i = 0; i < 200; i++)
            {
                var r = new Rezervacija
                {
                    id = i + 1,
                    korisnikID = "k" + (i % 100),
                    vrijemeRezervacije = pocetak.AddDays(rnd.Next(0, 365)).AddMinutes(rnd.Next(0, 1440)),
                    konacnaCijena = Math.Round(10 + rnd.NextDouble() * 90, 2),
                    status = rnd.Next(2) == 0 ? Status.CEKANJE : Status.IZVRSENA,
                    primjenjenPopust = rnd.Next(4) == 0
                };
                if (rnd.Next(20) != 0)
                    r.Termin = new Termin { id = i + 1, Teren = tereni[rnd.Next(tereni.Length)] };
                _rezervacije.Add(r);
            }
        }

        [Benchmark(Baseline = true)]
        public StatistikaIzvjestaja IzracunajStatistiku() => IzvjestajStatistika.IzracunajStatistiku(_rezervacije, _od, _do);

        [Benchmark]
        public StatistikaIzvjestaja IzracunajStatistiku2() => IzvjestajStatistika.IzracunajStatistiku2(_rezervacije, _od, _do);

        [Benchmark]
        public StatistikaIzvjestaja IzracunajStatistiku3() => IzvjestajStatistika.IzracunajStatistiku3(_rezervacije, _od, _do);

        [Benchmark]
        public StatistikaIzvjestaja IzracunajStatistiku4() => IzvjestajStatistika.IzracunajStatistiku4(_rezervacije, _od, _do);

        [Benchmark]
        public StatistikaIzvjestaja IzracunajStatistiku5() => IzvjestajStatistika.IzracunajStatistiku5(_rezervacije, _od, _do);

        [Benchmark]
        public StatistikaIzvjestaja IzracunajStatistikuRefaktorisano() => IzvjestajStatistika.IzracunajStatistikuRefaktorisano(_rezervacije, _od, _do);
    }
}
