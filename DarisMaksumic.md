# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:**[ Daris Maksumić]
* **Broj indeksa:** [20140]
* **Tim / Grupa:** [3/1]
* **Analizirana metoda:** TerminController.Index() 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

Originalna metoda nije sadržavala  petlje ni algoritme preračunavanja, iako je zadovoljavala uslov minimalne ciklomatske kompleksnosti 7. Metoda je proširena sa dvije foreach petlje za izračunavanje broja slobodnih i zauzetih termina te prosječne cijene filtriranih termina. Dodati su uslovii za provjeru statusa termina, te sprečavanje dijeljenja nulom, a rezultati su spremljeni u ViewBag. 

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):**[a5f0a38]

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `[17]` | `[20]` | `[Razlika zbog operatora && unutar LINQ predikata(kod filtriranja liste) i dva operatora ?. koji nisu posebno prikazani u kontrolnom grafu.]` |
| **Broj linija koda (LOC)** | - | `[68]` | - |
| **Indeks održavanja (MI)** | - | `[41]` | - |
| **Dubina nasljeđivanja / Coupling** | - | `[23]` | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 
  *(slika)*
* **Screenshot IDE Code Metrics alata:**
 ![Code Metrics](dodatak_izvjestaju/Daris_Maksumic/CodeMetrics.png)
* **Raspisane putanje u kontrolnom grafu:**

| **Putanja** | **Opis** | **Redoslijed čvorova** |
| :--- | :--- | :--- |
| **P1** | Administrator, bez filtera, prazna lista | `1 -> 2 -> 5 -> 11 -> 12 -> 15 -> 17 -> 19 -> 21 -> 22 -> 26 -> 27 -> 29 -> 30 -> 32 -> 33` |
| **P2** | Datum kraja je prije datuma početka | `1 -> 2 -> 3 -> 4 -> 7 -> 33` |
| **P3** | Obični korisnik, početni datum u prošlosti | `1 -> 2 -> 3 -> 5 -> 6 -> 8 -> 10 -> 33` |
| **P4** | Obični korisnik, završni datum u prošlosti | `1 -> 2 -> 5 -> 6 -> 8 -> 9 -> 10 -> 33` |
| **P5** | Radnik, bez filtera, prazna lista | `1 -> 2 -> 5 -> 6 -> 11 -> 12 -> 13 -> 15 -> 17 -> 19 -> 21 -> 22 -> 26 -> 27 -> 29 -> 30 -> 32 -> 33` |
| **P6** | Obični korisnik, bez filtera, prazna lista | `1 -> 2 -> 5 -> 6 -> 8 -> 9 -> 11 -> 12 -> 13 -> 14 -> 15 -> 17 -> 19 -> 21 -> 22 -> 26 -> 27 -> 29 -> 30 -> 32 -> 33` |
| **P7** | Administrator, filter početnog datuma, prazna lista | `1 -> 2 -> 3 -> 5 -> 11 -> 12 -> 15 -> 16 -> 17 -> 19 -> 21 -> 22 -> 26 -> 27 -> 29 -> 30 -> 32 -> 33` |
| **P8** | Administrator, filter završnog datuma, prazna lista | `1 -> 2 -> 5 -> 11 -> 12 -> 15 -> 17 -> 18 -> 19 -> 21 -> 22 -> 26 -> 27 -> 29 -> 30 -> 32 -> 33` |
| **P9** | Administrator, oba datuma ispravna, prazna lista | `1 -> 2 -> 3 -> 4 -> 5 -> 11 -> 12 -> 15 -> 16 -> 17 -> 18 -> 19 -> 21 -> 22 -> 26 -> 27 -> 29 -> 30 -> 32 -> 33` |
| **P10** | Administrator, filter sporta, prazna lista | `1 -> 2 -> 5 -> 11 -> 12 -> 15 -> 17 -> 19 -> 20 -> 21 -> 22 -> 26 -> 27 -> 29 -> 30 -> 32 -> 33` |
| **P11** | Administrator, jedan slobodan termin | `1 -> 2 -> 5 -> 11 -> 12 -> 15 -> 17 -> 19 -> 21 -> 22 -> 23 -> 25 -> 22 -> 26 -> 27 -> 28 -> 27 -> 29 -> 30 -> 31 -> 32 -> 33` |
| **P12** | Administrator, jedan zauzet termin | `1 -> 2 -> 5 -> 11 -> 12 -> 15 -> 17 -> 19 -> 21 -> 22 -> 23 -> 24 -> 22 -> 26 -> 27 -> 28 -> 27 -> 29 -> 30 -> 31 -> 32 -> 33` |
| **P13** | Administrator, dva slobodna termina | `1 -> 2 -> 5 -> 11 -> 12 -> 15 -> 17 -> 19 -> 21 -> 22 -> 23 -> 25 -> 22 -> 23 -> 25 -> 22 -> 26 -> 27 -> 28 -> 27 -> 28 -> 27 -> 29 -> 30 -> 31 -> 32 -> 33` |
| **P14** | Promjena uloge administratora u radnika (teorijski, neizvodljivo) | `1 -> 2 -> 5 -> 11 -> 12 -> 13 -> 15 -> 17 -> 19 -> 21 -> 22 -> 26 -> 27 -> 29 -> 30 -> 32 -> 33` |
| **P15** | Promjena uloge administratora u običnog korisnika (teorijski, neizvodljivo) | `1 -> 2 -> 5 -> 11 -> 12 -> 13 -> 14 -> 15 -> 17 -> 19 -> 21 -> 22 -> 26 -> 27 -> 29 -> 30 -> 32 -> 33` |
| **P16** | Početni datum je null, ali se primjenjuje njegov filter (teorijski, neizvodljivo) | `1 -> 2 -> 5 -> 11 -> 12 -> 15 -> 16 -> 17 -> 19 -> 21 -> 22 -> 26 -> 27 -> 29 -> 30 -> 32 -> 33` |
| **P17** | Prva foreach petlja ima 0, a druga 1 iteraciju (teorijski, neizvodljivo jer obje koriste istu listu) | `1 -> 2 -> 5 -> 11 -> 12 -> 15 -> 17 -> 19 -> 21 -> 22 -> 26 -> 27 -> 28 -> 27 -> 29 -> 30 -> 32 -> 33` |



### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** `[Ciklomatska kompleksnost metode od 20 ukazuje na potrebu za pojačanom kontrolom i podjelom metode na manje cjeline. Indeks održavanja od 41 manji je od 65, zbog čega metoda pripada kategoriji teških za održavanje. Primjenom code tuninga i refaktoringa potrebno je smanjiti kompleksnost te poboljšati čitljivost, održivost i testabilnost metode.]`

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
