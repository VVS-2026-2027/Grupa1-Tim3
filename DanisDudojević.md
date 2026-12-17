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

**Kratka analiza (maksimalno 3 rečenice):** `[Ciklomatska kompleksnost od 12 nalazi se u rasponu od 10 do 20, što prema predstavlja alarm za pojačanu kontrolu i podjelu modula. Indeks održavanja (MI), koji je 47, je manji od 65, pa metoda spada u kategoriju teških za održavanje. Zbog toga, preporučuje se podjela metode na manje i jednostavnije module kako bi se poboljšali održivost i testabilnost.]`

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `[unijeti hash]`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja             | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva)            | Naziv unit test metoda u kodu |
| :----------------------------- | :------------------: | :--------------------------------------------- | :---------------------------: |
| **Statement coverage**         |      `[Da/Ne]`       | `[npr. /]`                                     |
| **Branch (Decision) coverage** |      `[Da/Ne]`       | `[npr. /]`                                     |                               |
| **Condition coverage**         |      `[Da/Ne]`       | `[npr. Nema složenih uslova ili primijenjeno]` |                               |
| **MCDC coverage**              |      `[Da/Ne]`       | `[npr. Nema složenih uslova ili primijenjeno]` |                               |
| **Loop coverage**              |      `[Da/Ne]`       | `[npr. Nema petlji]`                           |                               |
| **Data flow coverage**         |      `[Da/Ne]`       | `[npr. Nema složenih uslova ili primijenjeno]` |                               |
| **Path coverage**              |      `[Da/Ne]`       | `[npr. Beskonačan broj puteva zbog petlje]`    |                               |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa  | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :-------- | :---------------------------- | :--------------- | :-------------------------- | :---------------------------------------------- |
| **TC-01** | `NazivTesta_1`                | `[ulaz]`         | `[izlaz]`                   | `[npr. 1 -> 2 -> 4 -> 8]`                       |
| **TC-02** | `NazivTesta_2`                | `[ulaz]`         | `[izlaz]`                   | `[npr. 1 -> 2 -> 3 -> 5 -> 8]`                  |
| **TC-03** | `[...]`                       | `[...]`          | `[...]`                     | `[...]`                                         |

### 2.3. Dokaz izvršavanja i pokrivenosti

**Screenshot Test Runner-a i Code Coverage alata:**
`(slika)`

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** `[npr. BenchmarkDotNet / Stopwatch (navesti broj iteracija)]`

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga          | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :------------------------------ | :-------------: | :------------------------ | :----------------------------------: | :-------------------------: | :-------------: | :--------------------: |
| **0. Baseline (prije tuninga)** |    `[hash]`     | Početno stanje metode     |             `[vrijeme]`              |        `[memorija]`         |    `[broj]`     |        `[broj]`        |
| **1. [Naziv tehnike 1]**        |    `[hash]`     | `[šta je urađeno]`        |             `[vrijeme]`              |        `[memorija]`         |    `[broj]`     |        `[broj]`        |
| **2. [Naziv tehnike 2]**        |    `[hash]`     | `[šta je urađeno]`        |             `[vrijeme]`              |        `[memorija]`         |    `[broj]`     |        `[broj]`        |
| **3. [Naziv tehnike 3]**        |    `[hash]`     | `[šta je urađeno]`        |             `[vrijeme]`              |        `[memorija]`         |    `[broj]`     |        `[broj]`        |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `[unijeti hash]`
**Kratka analiza (maksimalno 4 rečenice):** `[Prokomentarisati utjecaj tuninga na brzinu/memoriju i objasniti zašto je došlo do promjene McCabe metrike i Indeksa održavanja.]`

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
