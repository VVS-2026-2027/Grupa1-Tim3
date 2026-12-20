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

 **Git commit hash sa implementiranim testovima:** `[unijeti hash]`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | `[Da/Ne]` | `[npr. /]` |  
| **Branch (Decision) coverage** | `[Da/Ne]` | `[npr. /]` |  |
| **Condition coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **MCDC coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **Loop coverage** | `[Da/Ne]` | `[npr. Nema petlji]` | |
| **Data flow coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **Path coverage** | `[Da/Ne]` | `[npr. Beskonačan broj puteva zbog petlje]` |  |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `NazivTesta_1` | `[ulaz]` | `[izlaz]` | `[npr. 1 -> 2 -> 4 -> 8]` |
| **TC-02** | `NazivTesta_2` | `[ulaz]` | `[izlaz]` | `[npr. 1 -> 2 -> 3 -> 5 -> 8]` |
| **TC-03** | `[...]` | `[...]` | `[...]` | `[...]` |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  `(slika)`

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `[npr. BenchmarkDotNet / Stopwatch (navesti broj iteracija)]`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `[hash]` | Početno stanje metode | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **1. [Naziv tehnike 1]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **2. [Naziv tehnike 2]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **3. [Naziv tehnike 3]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `[unijeti hash]`
 **Kratka analiza (maksimalno 4 rečenice):** `[Prokomentarisati utjecaj tuninga na brzinu/memoriju i objasniti zašto je došlo do promjene McCabe metrike i Indeksa održavanja.]`

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `[unijeti hash]`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | `[npr. Extract Method]` | `[npr. Stavka 4 - Preduga metoda]` | `[Izdvojen blok za validaciju u zasebnu metodu]` |
| **2.** | `[npr. Replace Magic Number]` | `[npr. Stavka 12 - Magični brojevi]` | `[Uvedene konstante za koeficijente]` |
| **3.** | `[...]` | `[...]` | `[...]` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `[broj]` | `[broj]` | `[npr. -4]` |
| **Broj linija koda (LOC)** | `[broj]` | `[broj]` | `[npr. -12]` |
| **Indeks održavanja (MI)** | `[broj]` | `[broj]` | `[npr. +15]` |

 **Screenshot finalnog stanja Code Metrics alata:**
  `(slika)`

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** `[Kako je refaktoring utjecao na čitljivost i metrike?]`