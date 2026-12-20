using ESportskiCentar.Models;

namespace ESportskiCentar.Helpers
{
    public class IzvjestajStatistika
    {
        public static StatistikaIzvjestaja IzracunajStatistiku(
            List<Rezervacija> rezervacije, DateTime datumOd, DateTime datumDo)
        {
            if (rezervacije == null)                                                      
                throw new ArgumentNullException(nameof(rezervacije));

            var statistika = new StatistikaIzvjestaja();
            double najskuplja = double.MinValue;

            foreach (var r in rezervacije)                                                 
            {
                if (r.vrijemeRezervacije.Date < datumOd.Date ||                           
                    r.vrijemeRezervacije.Date > datumDo.Date)
                    continue;

                statistika.UkupnoRezervacija++;
                statistika.UkupnaZarada += r.konacnaCijena;

                if (r.status == Status.IZVRSENA)                                           
                    statistika.Izvrsenih++;
                else
                    statistika.NaCekanju++;

                if (r.primjenjenPopust)                                                    
                    statistika.SaPopustom++;

                if (r.konacnaCijena > najskuplja)                                          
                    najskuplja = r.konacnaCijena;
            }

            if (statistika.UkupnoRezervacija == 0)                                         
                return statistika;

            statistika.NajskupljaCijena = najskuplja;
            statistika.ProsjecnaCijena = Math.Round(statistika.UkupnaZarada / statistika.UkupnoRezervacija, 2);

            var zaradaPoSportu = new Dictionary<string, double>();
            foreach (var r in rezervacije)                                                 
            {
                if (r.vrijemeRezervacije.Date < datumOd.Date ||                            
                    r.vrijemeRezervacije.Date > datumDo.Date)
                    continue;

                if (r.Termin != null && r.Termin.Teren != null)                            
                {
                    string sport = r.Termin.Teren.sport.ToString();
                    if (zaradaPoSportu.ContainsKey(sport))                                 
                        zaradaPoSportu[sport] += r.konacnaCijena;
                    else
                        zaradaPoSportu[sport] = r.konacnaCijena;
                }
            }
            statistika.ZaradaPoSportu = zaradaPoSportu;
            return statistika;
        }

        // TUNING 1: spajanje petlji (loop jamming), jedan prolaz, jedna provjera opsega
        public static StatistikaIzvjestaja IzracunajStatistiku2(
            List<Rezervacija> rezervacije, DateTime datumOd, DateTime datumDo)
        {
            if (rezervacije == null)
                throw new ArgumentNullException(nameof(rezervacije));

            var statistika = new StatistikaIzvjestaja();
            double najskuplja = double.MinValue;
            var zaradaPoSportu = new Dictionary<string, double>();

            foreach (var r in rezervacije)
            {
                if (r.vrijemeRezervacije.Date < datumOd.Date ||
                    r.vrijemeRezervacije.Date > datumDo.Date)
                    continue;

                statistika.UkupnoRezervacija++;
                statistika.UkupnaZarada += r.konacnaCijena;

                if (r.status == Status.IZVRSENA)
                    statistika.Izvrsenih++;
                else
                    statistika.NaCekanju++;

                if (r.primjenjenPopust)
                    statistika.SaPopustom++;

                if (r.konacnaCijena > najskuplja)
                    najskuplja = r.konacnaCijena;

                if (r.Termin != null && r.Termin.Teren != null)
                {
                    string sport = r.Termin.Teren.sport.ToString();
                    if (zaradaPoSportu.ContainsKey(sport))
                        zaradaPoSportu[sport] += r.konacnaCijena;
                    else
                        zaradaPoSportu[sport] = r.konacnaCijena;
                }
            }

            if (statistika.UkupnoRezervacija == 0)
                return statistika;

            statistika.NajskupljaCijena = najskuplja;
            statistika.ProsjecnaCijena = Math.Round(statistika.UkupnaZarada / statistika.UkupnoRezervacija, 2);
            statistika.ZaradaPoSportu = zaradaPoSportu;
            return statistika;
        }

        // TUNING 2: izvlačenje invarijanti iz petlje (datumOd.Date, datumDo.Date)
        //           + keširanje ponovljenih podizraza u lokalne varijable
        //           + TryGetValue umjesto ContainsKey + indexer (jedno traženje u rječniku)

        public static StatistikaIzvjestaja IzracunajStatistiku3(
            List<Rezervacija> rezervacije, DateTime datumOd, DateTime datumDo)
        {
            if (rezervacije == null)
                throw new ArgumentNullException(nameof(rezervacije));

            var statistika = new StatistikaIzvjestaja();
            double najskuplja = double.MinValue;
            var zaradaPoSportu = new Dictionary<string, double>();
            DateTime od = datumOd.Date;
            DateTime doDatum = datumDo.Date;

            foreach (var r in rezervacije)
            {
                DateTime datum = r.vrijemeRezervacije.Date;
                if (datum < od || datum > doDatum)
                    continue;

                double cijena = r.konacnaCijena;
                statistika.UkupnoRezervacija++;
                statistika.UkupnaZarada += cijena;

                if (r.status == Status.IZVRSENA)
                    statistika.Izvrsenih++;
                else
                    statistika.NaCekanju++;

                if (r.primjenjenPopust)
                    statistika.SaPopustom++;

                if (cijena > najskuplja)
                    najskuplja = cijena;

                Teren? teren = r.Termin?.Teren;
                if (teren != null)
                {
                    string sport = teren.sport.ToString();
                    zaradaPoSportu.TryGetValue(sport, out double trenutno);
                    zaradaPoSportu[sport] = trenutno + cijena;
                }
            }

            if (statistika.UkupnoRezervacija == 0)
                return statistika;

            statistika.NajskupljaCijena = najskuplja;
            statistika.ProsjecnaCijena = Math.Round(statistika.UkupnaZarada / statistika.UkupnoRezervacija, 2);
            statistika.ZaradaPoSportu = zaradaPoSportu;
            return statistika;
        }
    }
}
