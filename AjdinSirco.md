# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Ajdin Sirćo
* **Broj indeksa:** 20118
* **Tim / Grupa:** [3/1]
* **Analizirana metoda:** `IzvjestajStatistika.IzracunajStatistiku()` (obračun statistike izvještaja, poziva se iz `IzvjestajController.Create()`)


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode
Izvorna logika izvještaja (`IzvjestajController.Create`) imala je ciklomatsku kompleksnost 3 i samo je brojala rezervacije (`Count`) i sabirala zaradu (`Sum`). Izdvojena je u čistu metodu `IzracunajStatistiku(rezervacije, datumOd, datumDo)` i proširena: filtriranje po opsegu datuma, brojanje izvršenih/na čekanju i sa popustom, najskuplja rezervacija, prosječna cijena zaokružena na 2 decimale i zarada po sportu (`Dictionary<string,double>`).

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `ceb5b0f`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `15` | `15` | `Identično` |
| **Broj linija koda (LOC)** | - | `55` | - |
| **Indeks održavanja (MI)** | - | `48` | - |
| **Dubina nasljeđivanja / Coupling** | - | `12` | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 
  ![Kontrolni graf](dodatak_izvjestaju\Ajdin_Sirćo\KontrolniGraf.jpeg)
* **Screenshot IDE Code Metrics alata:**
  ![Code Metrics](dodatak_izvjestaju\Ajdin_Sirćo\CodeMetrics.png)
* **Raspisane putanje u kontrolom grafu:** *(Iz nacrtanog kontrolnog grafa raspisati sve moguće putanje izvršenja koda na osnovu kojih će u nastavku biti kreirani testni slučajevi)*

| Putanja | Opis | Redoslijed čvorova |
| :--- | :--- | :--- |
| **P1** | `rezervacije == null` (baca se izuzetak) | `1 -> 2 -> 3 -> 28` |
| **P2** | prazna lista rezervacija (`UkupnoRezervacija == 0`, return) | `1 -> 2 -> 4 -> 5 -> 16 -> 17 -> 28` |
| **P3** | bazna putanja: jedna važeća rezervacija, status Izvršena, bez popusta, termin i teren postoje, novi sport | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28` |
| **P4** | kao P3, ali status nije Izvršena (na čekanju) | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 11 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28` |
| **P5** | kao P3, ali je primijenjen popust | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 13 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28` |
| **P6** | jedina rezervacija ima datum prije `datumOd` (preskače se, pa `UkupnoRezervacija == 0`) | `1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 16 -> 17 -> 28` |
| **P7** | jedina rezervacija ima datum poslije `datumDo` (preskače se, pa `UkupnoRezervacija == 0`) | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 5 -> 16 -> 17 -> 28` |
| **P8** | dvije važeće rezervacije, druga nije skuplja od najskuplje (`konacnaCijena <= najskuplja`), različiti sportovi | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28` |
| **P9** | prva rezervacija prije `datumOd`, druga važeća (preskakanje u obje petlje) | `1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28` |
| **P10** | prva rezervacija poslije `datumDo`, druga važeća (preskakanje u obje petlje) | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28` |
| **P11** | važeća rezervacija, ali `Termin == null` | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 19 -> 27 -> 28` |
| **P12** | važeća rezervacija, `Termin` postoji, ali `Termin.Teren == null` | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 19 -> 27 -> 28` |
| **P13** | dvije važeće rezervacije, druga skuplja, isti sport (ključ već postoji, `rjecnik[sport] +=`) | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 19 -> 27 -> 28` |
| **P14** | dvije važeće rezervacije, druga skuplja, različiti sportovi | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28` |
| **P15** | preskoči drugi foreach (teorijski, neizvodljivo jer `UkupnoRezervacija > 0` znači da lista nije prazna) | `1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 27 -> 28` |

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** `Ciklomatska kompleksnost 15 (isto kao ručno izračunato) prelazi uobičajeni prag od 10, što znači 15 nezavisnih putanja i zahtjevno testiranje, jer je potrebno najmanje 14 testnih slučajeva (jedna putanja je nedostižna). Maintainability Index od 48 je znatno niži od ostalih klasa u Helpers (100 i 75), a uz class coupling 12 i 55 linija (21 izvršna) u jednoj metodi vidi se da metoda radi previše stvari odjednom (filtriranje, brojanje statistike i grupisanje po sportu u dvije petlje). Razdvajanje na manje metode (npr. osnovna statistika i izračun cijena po sportu) smanjilo bi kompleksnost i povezanost te poboljšalo održivost i testabilnost.`

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `e1896c0`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)
| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | `Da` | `/` | `IzracunajStatistiku_NullLista_BacaArgumentNullException`, `IzracunajStatistiku_PraznaLista_VracaPraznuStatistiku`, `IzracunajStatistiku_JednaVazecaIzvrsenaBezPopusta_RacunaStatistiku`, `IzracunajStatistiku_VazecaNaCekanju_BrojiNaCekanju`, `IzracunajStatistiku_VazecaSaPopustom_BrojiPopust`, `IzracunajStatistiku_PrijeDatumOd_PreskaceSe`, `IzracunajStatistiku_PoslijeDatumDo_PreskaceSe`, `IzracunajStatistiku_TerminNull_NeDodajeUZaraduPoSportu`, `IzracunajStatistiku_TerenNull_NeDodajeUZaraduPoSportu`, `IzracunajStatistiku_DvijeVazeceIstiSportDrugaSkuplja_SabiraZaradu` |
| **Branch (Decision) coverage** | `Da` | `/` | `IzracunajStatistiku_PraznaLista_VracaPraznuStatistiku`, `IzracunajStatistiku_VazecaNaCekanju_BrojiNaCekanju`, `IzracunajStatistiku_VazecaSaPopustom_BrojiPopust`, `IzracunajStatistiku_PrijeDatumOd_PreskaceSe`, `IzracunajStatistiku_PoslijeDatumDo_PreskaceSe`, `IzracunajStatistiku_DvijeVazeceDrugaJeftinija_ZadrzavaPrvuNajskuplju`, `IzracunajStatistiku_TerminNull_NeDodajeUZaraduPoSportu`, `IzracunajStatistiku_TerenNull_NeDodajeUZaraduPoSportu`, `IzracunajStatistiku_DvijeVazeceIstiSportDrugaSkuplja_SabiraZaradu` |
| **Condition coverage** | `Da` | `/` | `IzracunajStatistiku_JednaVazecaIzvrsenaBezPopusta_RacunaStatistiku`, `IzracunajStatistiku_PrijeDatumOd_PreskaceSe`, `IzracunajStatistiku_PoslijeDatumDo_PreskaceSe`, `IzracunajStatistiku_TerminNull_NeDodajeUZaraduPoSportu`, `IzracunajStatistiku_TerenNull_NeDodajeUZaraduPoSportu` |
| **MCDC coverage** | `Da` | `/` | `IzracunajStatistiku_JednaVazecaIzvrsenaBezPopusta_RacunaStatistiku`, `IzracunajStatistiku_PrijeDatumOd_PreskaceSe`, `IzracunajStatistiku_PoslijeDatumDo_PreskaceSe`, `IzracunajStatistiku_TerminNull_NeDodajeUZaraduPoSportu`, `IzracunajStatistiku_TerenNull_NeDodajeUZaraduPoSportu` |
| **Loop coverage** | `Da` | `/` | `IzracunajStatistiku_PraznaLista_VracaPraznuStatistiku`, `IzracunajStatistiku_JednaVazecaIzvrsenaBezPopusta_RacunaStatistiku`, `IzracunajStatistiku_PrvaPrijeDatumOdDrugaVazeca_PreskacePrvu`, `IzracunajStatistiku_PrvaPoslijeDatumDoDrugaVazeca_PreskacePrvu`, `IzracunajStatistiku_DvijeVazeceIstiSportDrugaSkuplja_SabiraZaradu` |
| **Data flow coverage** | `Da` | `/` | `IzracunajStatistiku_PraznaLista_VracaPraznuStatistiku`, `IzracunajStatistiku_DvijeVazeceDrugaJeftinija_ZadrzavaPrvuNajskuplju`, `IzracunajStatistiku_DvijeVazeceIstiSportDrugaSkuplja_SabiraZaradu`, `IzracunajStatistiku_DvijeVazeceRazlicitiSportoviDrugaSkuplja_AzuriraNajskuplju` |
| **Path coverage** | `Da` | `Pokrivene sve izvodljive putanje P1–P14; P15 je teorijski nedostižna jer UkupnoRezervacija > 0 znači da lista nije prazna` | `Svi testovi TC-01 do TC-14` |

### 2.2. Dizajnirani testni slučajevi (Pregled)
| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `IzracunajStatistiku_NullLista_BacaArgumentNullException` | `null`, `2026-06-01`, `2026-06-30` | Baca `ArgumentNullException` | `P1` (`1 -> 2 -> 3 -> 28`) |
| **TC-02** | `IzracunajStatistiku_PraznaLista_VracaPraznuStatistiku` | `[]`, `2026-06-01`, `2026-06-30` | `UkupnoRezervacija = 0`, ostala polja `0` / prazan rječnik | `P2` (`1 -> 2 -> 4 -> 5 -> 16 -> 17 -> 28`) |
| **TC-03** | `IzracunajStatistiku_JednaVazecaIzvrsenaBezPopusta_RacunaStatistiku` | 1 rez. (`2026-06-10`, `50.0`, `IZVRSENA`, popust `false`, `FUDBAL`) | Ukupno=`1`, Zarada=`50.0`, Prosjek=`50.0`, Max=`50.0`, Izvršenih=`1`, NaČekanju=`0`, SaPopustom=`0`, `{FUDBAL: 50.0}` | `P3` (`1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28`) |
| **TC-04** | `IzracunajStatistiku_VazecaNaCekanju_BrojiNaCekanju` | 1 rez. (`2026-06-10`, `40.0`, `CEKANJE`, popust `false`, `FUDBAL`) | Izvršenih=`0`, NaČekanju=`1`, SaPopustom=`0` | `P4` (`1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 11 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28`) |
| **TC-05** | `IzracunajStatistiku_VazecaSaPopustom_BrojiPopust` | 1 rez. (`2026-06-10`, `30.0`, `IZVRSENA`, popust `true`, `FUDBAL`) | Izvršenih=`1`, SaPopustom=`1`, Zarada=`30.0` | `P5` (`1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 13 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28`) |
| **TC-06** | `IzracunajStatistiku_PrijeDatumOd_PreskaceSe` | 1 rez. (`datumOd - 1` i `-7` dana, `50.0`) | `UkupnoRezervacija = 0` | `P6` (`1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 16 -> 17 -> 28`) |
| **TC-07** | `IzracunajStatistiku_PoslijeDatumDo_PreskaceSe` | 1 rez. (`datumDo + 1` i `+7` dana, `50.0`) | `UkupnoRezervacija = 0` | `P7` (`1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 5 -> 16 -> 17 -> 28`) |
| **TC-08** | `IzracunajStatistiku_DvijeVazeceDrugaJeftinija_ZadrzavaPrvuNajskuplju` | 2 rez. (`FUDBAL` `60.0`, `TENIS` `40.0`) | Ukupno=`2`, Zarada=`100.0`, Prosjek=`50.0`, Max=`60.0`, `{FUDBAL: 60.0, TENIS: 40.0}` | `P8` (`1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28`) |
| **TC-09** | `IzracunajStatistiku_PrvaPrijeDatumOdDrugaVazeca_PreskacePrvu` | 1. rez. (`datumOd - 2` dana, `100.0`), 2. rez. (`2026-06-12`, `55.0`, `KOSARKA`) | Ukupno=`1`, Zarada=`55.0`, `{KOSARKA: 55.0}` | `P9` (`1 -> 2 -> 4 -> 5 -> 6 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28`) |
| **TC-10** | `IzracunajStatistiku_PrvaPoslijeDatumDoDrugaVazeca_PreskacePrvu` | 1. rez. (`datumDo + 2` dana, `100.0`), 2. rez. (`2026-06-12`, `45.0`, `PADEL`) | Ukupno=`1`, Zarada=`45.0`, `{PADEL: 45.0}` | `P10` (`1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28`) |
| **TC-11** | `IzracunajStatistiku_TerminNull_NeDodajeUZaraduPoSportu` | 1 rez. (`2026-06-10`, `50.0`, `Termin = null`) | Ukupno=`1`, Zarada=`50.0`, `ZaradaPoSportu` prazan | `P11` (`1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 19 -> 27 -> 28`) |
| **TC-12** | `IzracunajStatistiku_TerenNull_NeDodajeUZaraduPoSportu` | 1 rez. (`2026-06-10`, `50.0`, `Termin.Teren = null`) | Ukupno=`1`, Zarada=`50.0`, `ZaradaPoSportu` prazan | `P12` (`1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 19 -> 27 -> 28`) |
| **TC-13** | `IzracunajStatistiku_DvijeVazeceIstiSportDrugaSkuplja_SabiraZaradu` | 2 rez. (`FUDBAL`: `40.0`/`80.0` i `33.33`/`66.67`) | Ukupno=`2`, Zarada=`120.0`/`100.0`, Max=`80.0`/`66.67`, Prosjek=`60.0`/`50.0`, `{FUDBAL: 120.0 / 100.0}` | `P13` (`1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 19 -> 27 -> 28`) |
| **TC-14** | `IzracunajStatistiku_DvijeVazeceRazlicitiSportoviDrugaSkuplja_AzuriraNajskuplju` | 2 rez. (`FUDBAL` `30.0`, `TENIS` `70.0`) | Ukupno=`2`, Zarada=`100.0`, Prosjek=`50.0`, Max=`70.0`, `{FUDBAL: 30.0, TENIS: 70.0}` | `P14` (`1 -> 2 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 12 -> 14 -> 15 -> 5 -> 16 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 26 -> 19 -> 27 -> 28`) |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
![Test Runner](dodatak_izvjestaju/Ajdin_Sirćo/TestRunner.png)
![Code Coverage](dodatak_izvjestaju/Ajdin_Sirćo/CodeCoverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `[BenchmarkDotNet]`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `57e6976` | Početno stanje metode | `5.385 us` | `3.29 KB` | `15` | `48` |
| **1. Spajanje petlji (loop jamming)** `IzracunajStatistiku2` | `b2884f5` | `Dvije petlje preko iste liste spojene u jednu, provjera opsega radi se jednom.` | `4.783 us` | `3.29 KB` | `12` | `50` |
| **2. Minimiziranje rada unutar petlje** `IzracunajStatistiku3`| `fd90be3` | `datumOd.Date` i `datumDo.Date` izvučeni iz petlje, ponovljeni podizrazi keširani u lokalne varijable, `TryGetValue` umjesto `ContainsKey` + indeksera.  | `3.669 us` | `3.29 KB` | `11` | `47` |
| **3. Zamjena strukture podataka (lookup niz)** `IzracunajStatistiku4`| `6285048` | `Dictionary<string,double>` i `enum.ToString()` u petlji zamijenjeni nizovima indeksiranim sa `(int)sport`; rječnik se pravi na kraju. | `767.8 ns` | `696 B` | `12` | `46` |
| **4. `for` nad `Span<T>` umjesto `foreach` nad `List<T>`** `IzracunajStatistiku5` | `df0d555` | `CollectionsMarshal.AsSpan` i indeksirana petlja bez enumeratora. | `711.9 ns` | `696 B` | `12` | `45` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `df0d555`
 **Kratka analiza (maksimalno 4 rečenice):** `Tuning je ubrzao metodu sa 5.385 μs na 711.9 ns, a alociranu memoriju smanjio sa 3.29 KB na 696 B. Najveći efekat dala je faza 3, jer se u petlji više ne prave stringovi niti traži po hash-u, dok su jamming i minimiziranje rada u petlji dali umjerenija ubrzanja uz nepromijenjenu memoriju, a prelazak na Span u fazi 4 dao je tek mali dodatni dobitak. McCabe je pao sa 15 na 12 u fazi 1 jer je uklonjena druga petlja i duplirana provjera opsega, a na 11 u fazi 2 jer su keširanje i TryGetValue uklonili jedno grananje, dok je u fazi 3 porastao na 12 zbog dodatne provjere granica indeksa niza. Indeks održavanja je porastao sa 48 na 50 u fazi 1 (manje koda i manje dupliranja), a zatim pao na 47, 46 i 45, jer tuning dodaje lokalne varijable i low-level konstrukcije koje povećavaju Halsteadov obim i smanjuju čitljivost.`

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `36b552c`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract a routine | Routine Level Refactorings - Extract a routine | Izdvojene metode `DodajUUkupno`, `DodajZaraduZaSport`, `ZavrsiStatistiku` i `KreirajRjecnik`. |
| **2.** | Move a complex boolean expression into a well-named boolean function | Statement Level Refactorings - Move a complex boolean expression into a well-named boolean function | Duplirani uslov opsega (`datum < od \|\| datum > do`, dvaput) zamijenjen funkcijom `JeUOpsegu`. |
| **3.** | Replace a magic number with a named constant | Data Level Refactorings - Replace a magic number with a named constant | Broj decimala `2` zamijenjen konstantom `BrojDecimalaProsjeka`. |
| **4.** | Return as soon as you know the answer | Statement Level Refactorings - Return as soon as you know the answer | Rani povratak u `DodajZaraduZaSport` (Teren `null` ili nevažeći indeks) i `ZavrsiStatistiku` (`Ukupno == 0`) umjesto ugniježđenih `if` blokova. |
| **5.** | Substitute a simple algorithm for a complex algorithm | Routine Level Refactorings - Substitute a simple algorithm for a complex algorithm | Pomoćna promjenljiva `najskuplja = double.MinValue` zamijenjena jednostavnim pravilom `Ukupno == 1 \|\| cijena > Najskuplja` direktno u rezultatu. |
| **6.** | Rename a variable | Data Level Refactorings - Rename a variable with a clearer or more informative name | `od`/`doDatum` → `pocetak`/`kraj`, `zaradaSport`, `imaSport`. |


### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `12` | `3` | `-9` |
| **Broj linija koda (LOC)** | `58` | `23` | `-35` |
| **Indeks održavanja (MI)** | `45` | `60` | `+15` |

 **Screenshot finalnog stanja Code Metrics alata:**
  ![Final Code Metrics](dodatak_izvjestaju/Ajdin_Sirćo/FinalCodeMetrics.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** `Refaktoring je podjelom metode na manje cjeline sa jednom odgovornošću (JeUOpsegu, DodajUUkupno, DodajZaraduZaSport, ZavrsiStatistiku, KreirajRjecnik) smanjio ciklomatsku kompleksnost glavne metode sa 12 na 3, broj linija koda sa 58 na 23, a indeks održavanja povećao sa 45 na 60. Uvođenjem imenovane funkcije za uslov opsega, ranih povrataka i imenovane konstante uklonjena je duplirana logika i ugniježđena grananja, pa se tok metode čita kao niz jasno imenovanih koraka. Ukupna složenost nije nestala nego je raspoređena po malim metodama (svaka ima V(G) najviše 5), što je i poenta, jer se svaka može testirati i razumjeti zasebno, a performanse tuning verzije su zadržane, jer su zadržani nizovi umjesto rječnika.`