namespace ESportskiCentar.Helpers
{
    public class StatistikaIzvjestaja
    {
        public int UkupnoRezervacija { get; set; }
        public double UkupnaZarada { get; set; }
        public double ProsjecnaCijena { get; set; }
        public double NajskupljaCijena { get; set; }
        public int Izvrsenih { get; set; }
        public int NaCekanju { get; set; }
        public int SaPopustom { get; set; }
        public Dictionary<string, double> ZaradaPoSportu { get; set; } = new();
    }
}
