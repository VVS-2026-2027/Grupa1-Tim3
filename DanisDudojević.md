# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

- **Ime i prezime studenta:** [Danis Dudojević]
- **Broj indeksa:** [19931]
- **Tim / Grupa:** [3 / 1]
- **Analizirana metoda:** `PopustController.Edit()`

> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

Originalna metoda imala je ciklomatsku kompleksnost manju od 7 i nije sadržavala petlje i algoritme preračunavanja. Dodate su validacione provjere za opseg procenta (<= 0 || > 100) i broj rezervacija (<= 0), kao i for petlja koja za baznu cijenu od 50 KM računa prosječnu uštedu po rezervaciji i sprema rezultat u TempData["ProsjecnaUsteda"]. U else grani je prethodni LINQ upit zamijenjen ugniježđenim foreach petljama.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `[ed74e55]`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika                               | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :------------------------------------ | :------------: | :-------------------------------: | :----------------- |
| **Ciklomatska kompleksnost ($V(G)$)** |     `[12]`     |              `[12]`               | `[Identično]`      |
| **Broj linija koda (LOC)**            |       -        |              `[65]`               | -                  |
| **Indeks održavanja (MI)**            |       -        |              `[47]`               | -                  |
| **Dubina nasljeđivanja / Coupling**   |       -        |              `[21]`               | -                  |

### 1.2. Kontrolni graf i IDE Code Metrics

- **Rukom nacrtan kontrolni graf (CFG):**
  ![Kontrolni graf](dodatak_izvjestaju/Danis_Dudojević/KontrolniGraf.jpg)
- **Screenshot IDE Code Metrics alata:**
  ![Code Metrics](dodatak_izvjestaju/Danis_Dudojević/CodeMetrics.png)
- **Raspisane putanje u kontrolom grafu:** _(Iz nacrtanog kontrolnog grafa raspisati sve moguće putanje izvršenja koda na osnovu kojih će u nastavku biti kreirani testni slučajevi)_
  | Putanja | Opis | Redoslijed čvorova |
  | :--- | :--- | :--- |
  | **P1** | različit ID | `1 -> 2 -> 3 -> 25` |
  | **P2** | sve OK, preskoči for petlju (teorijski, neizvodljivo zbog validacije) | `1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 13 -> 14 -> 25` |
  | **P3** | sve OK, jedna iteracija for petlje | `1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 11 -> 13 -> 14 -> 25` |
  | **P4** | greška u bazi, popust ne postoji | `1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 11 -> 13 -> 15 -> 16 -> 25` |
  | **P5** | greška u bazi, popust postoji | `1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 11 -> 13 -> 15 -> 17 -> 25` |
  | **P6** | entry.Value je null | `1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 18 -> 19 -> 20 -> 19 -> 20 -> 21 -> 22 -> 23 -> 22 -> 19 -> 24 -> 25` |
  | **P7** | nema grešaka u Errors za trenutni entry | `1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 18 -> 19 -> 20 -> 21 -> 19 -> 20 -> 21 -> 22 -> 23 -> 22 -> 19 -> 24 -> 25` |
  | **P8** | preskoči foreach za greške (teorijski, neizvodljivo nakon Errors.Any() == true) | `1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 18 -> 19 -> 20 -> 21 -> 22 -> 19 -> 24 -> 25` |
  | **P9** | uđe u foreach i obradi greške | `1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 22 -> 19 -> 24 -> 25` |
  | **P10** | procenat <= 0 | `1 -> 2 -> 4 -> 5 -> 7 -> 9 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 22 -> 19 -> 24 -> 25` |
  | **P11** | procenat > 100 | `1 -> 2 -> 4 -> 6 -> 5 -> 7 -> 9 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 22 -> 19 -> 24 -> 25` |
  | **P12** | broj rezervacija <= 0 | `1 -> 2 -> 4 -> 6 -> 7 -> 8 -> 9 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 22 -> 19 -> 24 -> 25` |

### 1.3. Diskusija kvaliteta koda

**Kratka analiza (maksimalno 3 rečenice):** `[Ciklomatska kompleksnost od 12 nalazi se u rasponu od 10 do 20, što predstavlja alarm za pojačanu kontrolu i podjelu modula. Indeks održavanja (MI), koji je 47, je manji od 65, pa metoda spada u kategoriju teških za održavanje. Zbog toga, preporučuje se podjela metode na manje i jednostavnije module kako bi se poboljšali održivost i testabilnost.]`

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `[de347fe]`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja             | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva)                                                                                  |                                                                                                                                                                                                                         Naziv unit test metoda u kodu                                                                                                                                                                                                                         |
| :----------------------------- | :------------------: | :------------------------------------------------------------------------------------------------------------------- | :---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Statement coverage**         |        `[Da]`        | `[/]`                                                                                                                |                                                                                                                `Edit_RazlicitId_VracaNotFound`, `Edit_IspravanUnos_RacunaUsteduIRedirektuje`, `Edit_ModelStateNevalidan_UpisujeGreskuUTempData`, `Edit_KonkurentnaIzmjenaIPopustNePostoji_VracaNotFound`, `Edit_KonkurentnaIzmjenaIPopustPostoji_BacaIzuzetak`                                                                                                                |
| **Branch (Decision) coverage** |        `[Da]`        | `[/]`                                                                                                                | `Edit_RazlicitId_VracaNotFound`, `Edit_IspravanUnos_RacunaUsteduIRedirektuje`, `Edit_ProcenatVanOpsega_VracaViewSaGreskom`, `Edit_BrojRezervacijaNijePozitivan_VracaViewSaGreskom`, `Edit_ObaPoljaNeispravna_SpajaObjeGreske`, `Edit_DvijeGreskeNaJednomPolju_SpajaObje`, `Edit_EntryBezGresaka_PreskaceGa`, `Edit_ModelStateNevalidan_UpisujeGreskuUTempData`, `Edit_KonkurentnaIzmjenaIPopustNePostoji_VracaNotFound`, `Edit_KonkurentnaIzmjenaIPopustPostoji_BacaIzuzetak` |
| **Condition coverage**         |        `[Da]`        | `[/]`                                                                                                                |                                                                                                                                                                         `Edit_IspravanUnos_RacunaUsteduIRedirektuje`, `Edit_ProcenatVanOpsega_VracaViewSaGreskom`, `Edit_EntryBezGresaka_PreskaceGa`                                                                                                                                                                          |
| **MCDC coverage**              |        `[Da]`        | `[/]`                                                                                                                |                                                                                                                                                                                           `Edit_IspravanUnos_RacunaUsteduIRedirektuje`, `Edit_ProcenatVanOpsega_VracaViewSaGreskom`                                                                                                                                                                                           |
| **Loop coverage**              |        `[Da]`        | `[/]`                                                                                                                |                                                                                                                                                                      `Edit_IspravanUnos_RacunaUsteduIRedirektuje`, `Edit_ObaPoljaNeispravna_SpajaObjeGreske`, `Edit_DvijeGreskeNaJednomPolju_SpajaObje`                                                                                                                                                                       |
| **Data flow coverage**         |        `[Da]`        | `[/]`                                                                                                                |                                                                                                                                                                                            `Edit_IspravanUnos_RacunaUsteduIRedirektuje`, `Edit_ObaPoljaNeispravna_SpajaObjeGreske`                                                                                                                                                                                            |
| **Path coverage**              | `[Da (djelimično)]`  | `[Broj puteva je neograničen zbog petlji, pa su testirane izvodljive osnovne putanje. P2, P6 i P8 su neizvodljive.]` |                                            `Edit_RazlicitId_VracaNotFound`, `Edit_IspravanUnos_RacunaUsteduIRedirektuje`, `Edit_KonkurentnaIzmjenaIPopustNePostoji_VracaNotFound`, `Edit_KonkurentnaIzmjenaIPopustPostoji_BacaIzuzetak`, `Edit_EntryBezGresaka_PreskaceGa`, `Edit_ModelStateNevalidan_UpisujeGreskuUTempData`, `Edit_ProcenatVanOpsega_VracaViewSaGreskom`, `Edit_BrojRezervacijaNijePozitivan_VracaViewSaGreskom`                                            |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa  | Naziv unit test metode u kodu                           | Ulazni parametri                                     | Očekivani izlaz / ponašanje                                   | Koju granu / putanju pokriva (čvorovi sa CFG-a)      |
| :-------- | :------------------------------------------------------ | :--------------------------------------------------- | :------------------------------------------------------------ | :--------------------------------------------------- |
| **TC-01** | `Edit_RazlicitId_VracaNotFound`                         | `id=1, popust.id=2`                                  | `NotFound`                                                    | `1-2-3-25`                                           |
| **TC-02** | `Edit_IspravanUnos_RacunaUsteduIRedirektuje`            | `(broj, procenat) = (1,10), (2,20), (10,100), (1,1)` | `Redirect na Index, ušteda 5 / 10 / 50 / 0.5, podaci spašeni` | `1-2-4-6-7-9-10-11-(12-11)×n-13-14-25`               |
| **TC-03** | `Edit_ProcenatVanOpsega_VracaViewSaGreskom`             | `procenat = 0, -5`                                   | `View, greška za procenat`                                    | `1-2-4-5-7-9-18-19-20-21-22-23-22-19-24-25`          |
| **TC-04** | `Edit_ProcenatVanOpsega_VracaViewSaGreskom`             | `procenat = 100.01, 150`                             | `View, greška za procenat`                                    | `1-2-4-6-5-7-9-18-19-20-21-22-23-22-19-24-25`        |
| **TC-05** | `Edit_BrojRezervacijaNijePozitivan_VracaViewSaGreskom`  | `broj = 0, -1`                                       | `View, greška za broj`                                        | `1-2-4-6-7-8-9-18-19-20-21-22-23-22-19-24-25`        |
| **TC-06** | `Edit_ObaPoljaNeispravna_SpajaObjeGreske`               | `broj=0, procenat=0`                                 | `Obje greške`                                                 | `1-2-4-5-7-8-9-18-(19-20-21-22-23-22)×2-19-24-25`    |
| **TC-07** | `Edit_DvijeGreskeNaJednomPolju_SpajaObje`               | `dvije ručno dodane greške`                          | `Obje poruke`                                                 | `1-2-4-6-7-9-18-19-20-21-22-23-22-23-22-19-24-25`    |
| **TC-08** | `Edit_EntryBezGresaka_PreskaceGa`                       | `jedan unos bez greške, jedan s greškom`             | `Samo poruka za procenat`                                     | `1-2-4-6-7-9-18-19-20-21-19-20-21-22-23-22-19-24-25` |
| **TC-09** | `Edit_ModelStateNevalidan_UpisujeGreskuUTempData`       | `ručno dodana greška "Naziv"`                        | `View, isti model, poruka u TempData`                         | `1-2-4-6-7-9-18-19-20-21-22-23-22-19-24-25`          |
| **TC-10** | `Edit_KonkurentnaIzmjenaIPopustNePostoji_VracaNotFound` | `id=999, izuzetak uključen`                          | `NotFound`                                                    | `1-2-4-6-7-9-10-11-12-11-13-15-16-25`                |
| **TC-11** | `Edit_KonkurentnaIzmjenaIPopustPostoji_BacaIzuzetak`    | `postojeći id, izuzetak uključen`                    | `DbUpdateConcurrencyException`                                | `1-2-4-6-7-9-10-11-12-11-13-15-17-25`                |

### 2.3. Dokaz izvršavanja i pokrivenosti

**Screenshot Test Runner-a i Code Coverage alata:**

![Test Runner](dodatak_izvjestaju/Danis_Dudojević/TestRunner.png)

![Code Coverage](dodatak_izvjestaju/Danis_Dudojević/CodeCoverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** `[BenchmarkDotNet]`

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga                                 | Git Commit Hash | Opis izmjene (1 rečenica)                                                                                           | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :----------------------------------------------------- | :-------------: | :------------------------------------------------------------------------------------------------------------------ | :----------------------------------: | :-------------------------: | :-------------: | :--------------------: |
| **0. Baseline (prije tuninga)**                        |    `5b7af6b`    | Početno stanje metode                                                                                               |              `2.545 μs`              |          `3.47 KB`          |      `12`       |          `47`          |
| **1. StringBuilder**                                   |    `7824355`    | Zamijenjena konkatenacija stringova (+=) u else grani sa StringBuilder.                                             |              `2.400 μs`              |          `3.47 KB`          |      `11`       |          `47`          |
| **2. Minimiziranje rada unutar petlje**                |    `0873974`    | Konstantni izraz baznaCijena \* (popust.procenat / 100.0) izvučen izvan for petlje u varijablu ustedaPoRezervaciji. |              `2.265 μs`              |          `3.47 KB`          |      `11`       |          `46`          |
| **3. Inicijalizacija za vrijeme kompilacije**          |    `6508463`    | Lokalna varijabla baznaCijena zamijenjena konstantom na nivou klase (private const double BAZNA_CIJENA = 50.0).     |              `2.402 μs`              |          `3.47 KB`          |      `11`       |          `47`          |
| **4. Redukcija jačine operacija (eliminacija petlje)** |    `a74649f`    | Uklonjena for petlja i naknadno dijeljenje te zamijenjeni direktnim matematičkim izrazom.                           |              `2.309 μs`              |          `3.47 KB`          |      `10`       |          `48`          |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `[a74649f]`
**Kratka analiza (maksimalno 4 rečenice):** `[Optimizacije su blago ubrzale metodu sa 2.545 μs na 2.309 μs. Memorija je ostala ista (3.47 KB) u svim verzijama jer se u testu slao ispravan unos, pa se else grana sa StringBuilderom nije ni izvršavala. McCabe kompleksnost je pala sa 12 na 11 u Edit1 (jednostavnija provjera u else grani) i na 10 u Edit4 jer je izbačena for petlja. Zbog toga je i Indeks održavanja (MI) skočio sa 47 na 48 u Edit4.]`

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `[unijeti hash]`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike     | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu                      |
| :-------: | :---------------------------- | :------------------------------------ | :----------------------------------------------- |
|  **1.**   | `[npr. Extract Method]`       | `[npr. Stavka 4 - Preduga metoda]`    | `[Izdvojen blok za validaciju u zasebnu metodu]` |
|  **2.**   | `[npr. Replace Magic Number]` | `[npr. Stavka 12 - Magični brojevi]`  | `[Uvedene konstante za koeficijente]`            |
|  **3.**   | `[...]`                       | `[...]`                               | `[...]`                                          |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics)                | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :------------------------------------ | :---------------------------: | :---------------------------: | :-----------------: |
| **Ciklomatska kompleksnost ($V(G)$)** |           `[broj]`            |           `[broj]`            |     `[npr. -4]`     |
| **Broj linija koda (LOC)**            |           `[broj]`            |           `[broj]`            |    `[npr. -12]`     |
| **Indeks održavanja (MI)**            |           `[broj]`            |           `[broj]`            |    `[npr. +15]`     |

**Screenshot finalnog stanja Code Metrics alata:**
`(slika)`

### 4.3. Zaključak o refaktoringu

**Kratka analiza (maksimalno 3 rečenice):** `[Kako je refaktoring utjecao na čitljivost i metrike?]`
