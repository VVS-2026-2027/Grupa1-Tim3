# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

- **Ime i prezime studenta:** Rijad Kasapović
- **Broj indeksa:** 19852
- **Tim / Grupa:** Grupa1-Tim3
- **Analizirana metoda:** `CijenaRezervacije.IzracunajKonacnuCijenu()` (poziva se iz `RezervacijaController.Create()`)

> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

Originalni obračun cijene u `RezervacijaController.Create()` imao je ciklomatsku kompleksnost 2 i nije sadržavao petlje. Obračun je izdvojen u metodu `CijenaRezervacije.IzracunajKonacnuCijenu()`, gdje su dodate provjere za negativnu cijenu (< 0) i popust veći od 100%, kao i zaokruživanje cijene na dvije decimale. Prethodni LINQ upiti (`CountAsync` i `OrderByDescending`) zamijenjeni su sa dvije foreach petlje, gdje jedna broji rezervacije korisnika u tekućem mjesecu, a druga traži najveći dostupni popust.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `b517999`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `[9]` | `[9]` | `[Identično]` |
| **Broj linija koda (LOC)** | - | `[25]` | - |
| **Indeks održavanja (MI)** | - | `[59]` | - |
| **Dubina nasljeđivanja / Coupling** | - | `[6]` | - |

### 1.2. Kontrolni graf i IDE Code Metrics

- **Rukom nacrtan kontrolni graf (CFG):**
  ![Kontrolni graf](dodatak_izvjestaju/Rijad_Kasapović/KontrolniGraf1.jpg)
    ![Kontrolni graf](dodatak_izvjestaju/Rijad_Kasapović/KontrolniGraf2.jpg)
- **Screenshot IDE Code Metrics alata:**
  ![Code Metrics](dodatak_izvjestaju/Rijad_Kasapović/CodeMetrics.png)
- **Raspisane putanje u kontrolom grafu:**
  | Putanja | Opis | Redoslijed čvorova |
  | :--- | :--- | :--- |
  | **P1** | negativna cijena | `1 -> 2 -> 16` |
  | **P2** | prazne liste | `1 -> 3 -> 4 -> 8 -> 9 -> 13 -> 15 -> 16` |
  | **P3** | rezervacija iz drugog mjeseca | `1 -> 3 -> 4 -> 5 -> 4 -> 8 -> 9 -> 10 -> 9 -> 13 -> 15 -> 16` |
  | **P4** | rezervacija iz druge godine | `1 -> 3 -> 4 -> 5 -> 6 -> 4 -> 8 -> 9 -> 10 -> 9 -> 13 -> 15 -> 16` |
  | **P5** | popust primijenjen | `1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 4 -> 8 -> 9 -> 10 -> 11 -> 12 -> 9 -> 13 -> 15 -> 16` |
  | **P6** | popust veći od 100% | `1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 4 -> 8 -> 9 -> 10 -> 11 -> 12 -> 9 -> 13 -> 14 -> 15 -> 16` |
  | **P7** | drugi popust manji | `1 -> 3 -> 4 -> 8 -> 9 -> 10 -> 11 -> 12 -> 9 -> 10 -> 11 -> 9 -> 13 -> 15 -> 16` |
  | **P8** | rezervacija bez popusta | `1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 4 -> 8 -> 9 -> 13 -> 15 -> 16` |
  | **P9** | popust sa pragom 0 | `1 -> 3 -> 4 -> 8 -> 9 -> 10 -> 11 -> 12 -> 9 -> 13 -> 15 -> 16` |

### 1.3. Diskusija kvaliteta koda

**Kratka analiza (maksimalno 3 rečenice):** `[Ciklomatska kompleksnost od 9 je ispod granice od 10, pa je metoda prihvatljive složenosti. Indeks održavanja (MI) je 59, što je manje od 65, pa metoda spada u kategoriju teških za održavanje. Metoda radi tri stvari odjednom (brojanje, izbor popusta i obračun), pa je kandidat za podjelu na manje metode.]`

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `[fd6edff]`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | `[Da]` | `[/]` | `NegativnaCijena_BacaIzuzetak`, `RezervacijaUMjesecu_PopustVeciOd100_CijenaNula` |
| **Branch (Decision) coverage** | `[Da]` | `[/]` | `BezRezervacijaIBezPopusta_VracaOsnovnuCijenu`, `RezervacijaIzDrugogMjeseca_NeDobijaPopust`, `RezervacijaIzDrugeGodine_NeDobijaPopust`, `DvaPopusta_ZadrzavaVeciProcenat` |
| **Condition coverage** | `[Da]` | `[/]` | `KombinacijeUslovaMjesecGodina` |
| **MCDC coverage** | `[Da]` | `[/]` | `KombinacijeUslovaMjesecGodina`, `MCDC_PragIspunjenIVeciProcenat`, `MCDC_PragNijeIspunjen`, `MCDC_PragIspunjenAliManjiProcenat` |
| **Loop coverage** | `[Da]` | `[/]` | `PetljaRezervacija_RazlicitBrojProlaza`, `PetljaPopusta_RazlicitBrojProlaza` |
| **Data flow coverage** | `[Da]` | `[/]` | `DataFlow_ZaokruzivanjeNaDvijeDecimale` |
| **Path coverage** | `[Da (djelimično)]` | `[Broj puteva je neograničen zbog petlji, pa je testirano 9 osnovnih putanja.]` | `RezervacijaUMjesecuBezPopusta_VracaOsnovnuCijenu`, `PopustSaPragomNula_PrimjenjujeSeBezRezervacija` + testovi iznad |

### 2.2. Dizajnirani testni slučajevi (Pregled)

(Svi nazivi počinju sa `IzracunajKonacnuCijenu_`, osnovna cijena je 50 KM.)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `NegativnaCijena_BacaIzuzetak` | `cijena=-10` | `ArgumentException` | `P1` |
| **TC-02** | `BezRezervacijaIBezPopusta_VracaOsnovnuCijenu` | `prazne liste` | `50` | `P2` |
| **TC-03** | `RezervacijaIzDrugogMjeseca_NeDobijaPopust` | `rez. 11/2026, popust (1, 10%)` | `50` | `P3` |
| **TC-04** | `RezervacijaIzDrugeGodine_NeDobijaPopust` | `rez. 12/2025, popust (1, 10%)` | `50` | `P4` |
| **TC-05** | `MCDC_PragIspunjenIVeciProcenat` | `rez. 12/2026, popust (1, 10%)` | `45` | `P5` |
| **TC-06** | `RezervacijaUMjesecu_PopustVeciOd100_CijenaNula` | `rez. 12/2026, popust (1, 150%)` | `0` | `P6` |
| **TC-07** | `DvaPopusta_ZadrzavaVeciProcenat` | `popusti (0, 20%), (0, 10%)` | `40` | `P7` |
| **TC-08** | `RezervacijaUMjesecuBezPopusta_VracaOsnovnuCijenu` | `rez. 12/2026, bez popusta` | `50` | `P8` |
| **TC-09** | `PopustSaPragomNula_PrimjenjujeSeBezRezervacija` | `popust (0, 10%)` | `45` | `P9` |
| **TC-10** | `KombinacijeUslovaMjesecGodina` | `mjesec/godina: TT, FT, TF, FF` | `45, 50, 50, 50` | `5-6` |
| **TC-11** | `MCDC_PragNijeIspunjen` | `rez. 12/2026, popust (3, 10%)` | `50` | `10-11` |
| **TC-12** | `MCDC_PragIspunjenAliManjiProcenat` | `popusti (0, 30%), (0, 10%)` | `35` | `10-11` |
| **TC-13** | `PetljaRezervacija_RazlicitBrojProlaza` | `0, 1, 2, 5 rezervacija` | `50, 45, 40, 35` | `4-5-6-7` |
| **TC-14** | `PetljaPopusta_RazlicitBrojProlaza` | `0, 1, 2, 4 popusta` | `50, 47.5, 45, 40` | `9-10-11-12` |
| **TC-15** | `DataFlow_ZaokruzivanjeNaDvijeDecimale` | `cijena=33.33, popust (0, 10%)` | `30` | `15` |

### 2.3. Dokaz izvršavanja i pokrivenosti

**Screenshot Test Runner-a i Code Coverage alata:**

![Test Runner](dodatak_izvjestaju/Rijad_Kasapović/TestRunner.png)

![Code Coverage](dodatak_izvjestaju/Rijad_Kasapović/CodeCoverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** `[Stopwatch, 100 000 pokretanja, Release]`

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `[b517999]` | Početno stanje metode | `[19.642 μs]` | `[~0 B]` | `[9]` | `[59]` |
| **1. Minimiziranje rada unutar petlje** | `[f520def]` | `sada.Month` i `sada.Year` izračunati jednom prije petlje. | `[12.810 μs]` | `[~0 B]` | `[9]` | `[57]` |
| **2. Redukcija jačine operacija** | `[ae298f2]` | Umjesto `Month` i `Year` porede se samo dva datuma (početak i kraj mjeseca). | `[7.682 μs]` | `[~0 B]` | `[9]` | `[57]` |
| **3. Prekid petlje čim je rezultat poznat** | `[65b5de3]` | Brojanje se prekida (`break`) kad se dostigne najveći prag popusta. | `[1.321 μs]` | `[~0 B]` | `[12]` | `[53]` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `[65b5de3]`

**Kratka analiza (maksimalno 4 rečenice):** `[Vrijeme se smanjilo sa 19.642 μs na 1.321 μs, a najveći dobitak je dao prekid petlje jer se ne pregledaju sve rezervacije. Memorija je ostala ~0 B u svim verzijama jer metoda radi samo sa brojevima i datumima i ne pravi nove objekte. McCabe je ostao 9 nakon prve dvije tehnike, a nakon treće je porastao na 12 zbog dodatne petlje i dva if-a. Zbog dužeg i složenijeg koda MI je pao sa 59 na 53.]`

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `[4cfc4a8]`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract a routine | Refaktoring na nivou metode - Izdvojiti metodu | Metoda podijeljena na 6 manjih privatnih metoda (`ProvjeriOsnovnuCijenu`, `NajveciPotrebanBroj`, `BrojRezervacijaUMjesecu`, `JeUMjesecu`, `NajveciDostupniProcenat`, `PrimijeniPopust`). |
| **2.** | Replace a magic number with a named constant | Refaktoring na nivou podataka - Zamijeniti magične brojeve imenovanom konstantom | Brojevi 100 i 2 zamijenjeni konstantama `MaksimalniProcenat` i `BrojDecimala`. |
| **3.** | Move a complex boolean expression into a well-named boolean function | Refaktoring na nivou iskaza - Pomjeriti kompleksni logički izraz u dobro imenovanu logičku funkciju | Uslov `vrijeme >= pocetak && vrijeme < kraj` premješten u metodu `JeUMjesecu()`. |
| **4.** | Substitute a simple algorithm for a complex algorithm | Refaktoring na nivou metode - Zamijeniti složeni algoritam jednostavnijim | if-ovi za traženje maksimuma i ograničenje na 100% zamijenjeni sa `Math.Max` i `Math.Min`. |
| **5.** | Use break or return instead of a loop control variable | Refaktoring na nivou iskaza - Koristiti break ili return umjesto kontrolne varijable petlje | U `BrojRezervacijaUMjesecu` se koristi `continue` i `return` čim je rezultat poznat, umjesto ugniježđenog if-a sa `break`. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `[12]` | `[1]` | `[-11]` |
| **Broj linija koda (LOC)** | `[41]` | `[10]` | `[-31]` |
| **Indeks održavanja (MI)** | `[53]` | `[71]` | `[+18]` |  

**Screenshot finalnog stanja Code Metrics alata:**

![Final Code Metrics](dodatak_izvjestaju/Rijad_Kasapović/FinalCodeMetrics.png)

### 4.3. Zaključak o refaktoringu

**Kratka analiza (maksimalno 3 rečenice):** `[Podjelom metode na 6 manjih metoda ciklomatska kompleksnost glavne metode je pala sa 12 na 1, broj linija sa 41 na 10, a MI je porastao sa 53 na 71. Najsloženija pomoćna metoda ima CC 4, pa je svaki dio lakše razumjeti i posebno testirati. Ponašanje je ostalo isto, što potvrđuje test SveVerzije_DajuIstiRezultatKaoOriginal, a vrijeme izvršavanja (1.559 μs) je ostalo blizu vremena nakon tuninga (1.321 μs).]`