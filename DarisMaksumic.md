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

  ![Kontrolni graf - prvi dio](dodatak_izvjestaju/Daris_Maksumic/KontrolniGraf1.jpg)

  ![Kontrolni graf - drugi dio](dodatak_izvjestaju/Daris_Maksumic/KontrolniGraf2.jpg)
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

 **Git commit hash sa implementiranim testovima:** `[53043e8]`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | `[Da]` | `[/]` | `Index_PraznaLista_VracaPraznuStatistiku`, `Index_NeispravanRaspon_VracaViewSaGreskom`, `Index_DatumUProslosti_VracaViewSaGreskom`, `Index_DatumskiFilteri_VracaView`, `Index_FilterSporta_VracaPraznuListu`, `Index_JedanTermin_RacunaStatistiku`, `Index_KombinovaniFilteri_VracaFiltriraneTermine` |
| **Branch (Decision) coverage** | `[Da]` | `[/]` | `Index_PraznaLista_VracaPraznuStatistiku`, `Index_NeispravanRaspon_VracaViewSaGreskom`, `Index_DatumUProslosti_VracaViewSaGreskom`, `Index_OstaleUloge_VracaPraznuStatistiku`, `Index_DatumskiFilteri_VracaView`, `Index_FilterSporta_VracaPraznuListu`, `Index_JedanTermin_RacunaStatistiku`, `Index_PrivilegovanaUlogaDatumUProslosti_VracaView`, `Index_KorisnikDatumUBuducnosti_VracaView`, `Index_RazliciteUloge_FiltriraTermine` |
| **Condition coverage** | `[Da]` | `[/]` | `Index_NeispravanRaspon_VracaViewSaGreskom`, `Index_DatumUProslosti_VracaViewSaGreskom`, `Index_OstaleUloge_VracaPraznuStatistiku`, `Index_DatumskiFilteri_VracaView`, `Index_FilterSporta_VracaPraznuListu`, `Index_PrivilegovanaUlogaDatumUProslosti_VracaView`, `Index_KorisnikDatumUBuducnosti_VracaView`, `Index_RazliciteUloge_FiltriraTermine`, `Index_KombinovaniFilteri_VracaFiltriraneTermine` |
| **MCDC coverage** | `[Da (djelimično)]` | `[Potpuni MC/DC prve složene odluke nije ostvariv zbog međusobne zavisnosti uslova koji provjeravaju postojanje i redoslijed datuma, čime je onemogućeno dokazivanje nezavisnog utjecaja prva dva uslova.]` | `Index_PraznaLista_VracaPraznuStatistiku`, `Index_NeispravanRaspon_VracaViewSaGreskom`, `Index_DatumskiFilteri_VracaView`, `Index_DatumUProslosti_VracaViewSaGreskom`, `Index_OstaleUloge_VracaPraznuStatistiku`, `Index_PrivilegovanaUlogaDatumUProslosti_VracaView`, `Index_KorisnikDatumUBuducnosti_VracaView`, `Index_RazliciteUloge_FiltriraTermine` |
| **Loop coverage** | `[Da]` | `[Testirane su 0, 1, 2 i 5 iteracija. Maksimalan broj iteracija nije definisan, pa slučajevi n-1, n i n+1 nisu testirani.]` | `Index_PraznaLista_VracaPraznuStatistiku`, `Index_JedanTermin_RacunaStatistiku`, `Index_DvaSlobodnaTermina_RacunaStatistiku`, `Index_RazliciteUloge_FiltriraTermine` |
| **Data flow coverage** | `[Da]` | `[/]` | `Index_PraznaLista_VracaPraznuStatistiku`, `Index_JedanTermin_RacunaStatistiku`, `Index_DvaSlobodnaTermina_RacunaStatistiku`, `Index_RazliciteUloge_FiltriraTermine`, `Index_KombinovaniFilteri_VracaFiltriraneTermine` |
| **Path coverage** | `[Da (djelimično)]` | `[Broj puteva je neograničen zbog petlji, pa su testirane izvodljive osnovne putanje P1-P13, dok su P14-P17 neizvodljive.]` | `Index_PraznaLista_VracaPraznuStatistiku`, `Index_NeispravanRaspon_VracaViewSaGreskom`, `Index_DatumUProslosti_VracaViewSaGreskom`, `Index_OstaleUloge_VracaPraznuStatistiku`, `Index_DatumskiFilteri_VracaView`, `Index_FilterSporta_VracaPraznuListu`, `Index_JedanTermin_RacunaStatistiku`, `Index_DvaSlobodnaTermina_RacunaStatistiku` |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Index_PraznaLista_VracaPraznuStatistiku` | `Administrator, bez filtera, prazna baza` | `Prazna lista, 0 slobodnih, 0 zauzetih, prosjek null` | `1-2-5-11-12-15-17-19-21-22-26-27-29-30-32-33` |
| **TC-02** | `Index_NeispravanRaspon_VracaViewSaGreskom` | `Administrator, datumOd=danas+5, datumDo=danas+2` | `Prazna lista, greška neispravnog raspona` | `1-2-3-4-7-33` |
| **TC-03** | `Index_DatumUProslosti_VracaViewSaGreskom` | `Korisnik, datumOd=danas-2, datumDo=null` | `Prazna lista, greška pretrage u prošlosti` | `1-2-3-5-6-8-10-33` |
| **TC-04** | `Index_DatumUProslosti_VracaViewSaGreskom` | `Korisnik, datumOd=null, datumDo=danas-2` | `Prazna lista, greška pretrage u prošlosti` | `1-2-5-6-8-9-10-33` |
| **TC-05** | `Index_OstaleUloge_VracaPraznuStatistiku` | `Radnik, bez filtera, prazna baza` | `Prazna lista, 0 slobodnih, 0 zauzetih, prosjek null` | `1-2-5-6-11-12-13-15-17-19-21-22-26-27-29-30-32-33` |
| **TC-06** | `Index_OstaleUloge_VracaPraznuStatistiku` | `Korisnik, bez filtera, prazna baza` | `Prazna lista, 0 slobodnih, 0 zauzetih, prosjek null` | `1-2-5-6-8-9-11-12-13-14-15-17-19-21-22-26-27-29-30-32-33` |
| **TC-07** | `Index_DatumskiFilteri_VracaView` | `Administrator, datumOd=danas+2, datumDo=null` | `Prazna lista, ModelState validan, ViewBag.DatumOd postavljen, DatumDo=null` | `1-2-3-5-11-12-15-16-17-19-21-22-26-27-29-30-32-33` |
| **TC-08** | `Index_DatumskiFilteri_VracaView` | `Administrator, datumOd=null, datumDo=danas+5` | `Prazna lista, ModelState validan, ViewBag.DatumDo postavljen, DatumOd=null` | `1-2-5-11-12-15-17-18-19-21-22-26-27-29-30-32-33` |
| **TC-09** | `Index_DatumskiFilteri_VracaView` | `Administrator, datumOd=danas+2, datumDo=danas+5` | `Prazna lista, ModelState validan, oba datuma postavljena u ViewBag` | `1-2-3-4-5-11-12-15-16-17-18-19-21-22-26-27-29-30-32-33` |
| **TC-10** | `Index_FilterSporta_VracaPraznuListu` | `Administrator, sport=FUDBAL, termin za TENIS` | `Prazna lista, ViewBag.Sport=FUDBAL` | `1-2-5-11-12-15-17-19-20-21-22-26-27-29-30-32-33` |
| **TC-11** | `Index_JedanTermin_RacunaStatistiku` | `Administrator, rezervisan=false, cijena=20` | `1 slobodan, 0 zauzetih, prosjek 20` | `1-2-5-11-12-15-17-19-21-22-23-25-22-26-27-28-27-29-30-31-32-33` |
| **TC-12** | `Index_JedanTermin_RacunaStatistiku` | `Administrator, rezervisan=true, cijena=20` | `0 slobodnih, 1 zauzet, prosjek 20` | `1-2-5-11-12-15-17-19-21-22-23-24-22-26-27-28-27-29-30-31-32-33` |
| **TC-13** | `Index_DvaSlobodnaTermina_RacunaStatistiku` | `Administrator, 2 slobodna termina, cijene 10 i 30` | `2 slobodna, 0 zauzetih, prosjek 20` | `1-2-5-11-12-15-17-19-21-22-(23-25-22)x2-26-27-(28-27)x2-29-30-31-32-33` |
| **TC-14** | `Index_PrivilegovanaUlogaDatumUProslosti_VracaView` | `Administrator, datumOd=danas-2` | `Prazna lista, ModelState validan` | `1-2-3-5-11-12-15-16-17-19-21-22-26-27-29-30-32-33` |
| **TC-15** | `Index_PrivilegovanaUlogaDatumUProslosti_VracaView` | `Radnik, datumOd=danas-2` | `Prazna lista, ModelState validan` | `1-2-3-5-6-11-12-13-15-16-17-19-21-22-26-27-29-30-32-33` |
| **TC-16** | `Index_KorisnikDatumUBuducnosti_VracaView` | `Korisnik, datumOd=danas+2, datumDo=null` | `Prazna lista, ModelState validan` | `1-2-3-5-6-8-9-11-12-13-14-15-16-17-19-21-22-26-27-29-30-32-33` |
| **TC-17** | `Index_KorisnikDatumUBuducnosti_VracaView` | `Korisnik, datumOd=null, datumDo=danas+2` | `Prazna lista, ModelState validan` | `1-2-5-6-8-9-11-12-13-14-15-17-18-19-21-22-26-27-29-30-32-33` |
| **TC-18** | `Index_RazliciteUloge_FiltriraTermine` | `Administrator, 5 termina, bez filtera` | `5 sortiranih termina, 3 slobodna, 2 zauzeta, prosjek 32` | `1-2-5-11-12-15-17-19-21-22-23-25-22-(23-24-22)x2-(23-25-22)x2-26-27-(28-27)x5-29-30-31-32-33` |
| **TC-19** | `Index_RazliciteUloge_FiltriraTermine` | `Radnik, 5 termina, bez filtera` | `5 sortiranih termina, 3 slobodna, 2 zauzeta, prosjek 32` | `1-2-5-6-11-12-13-15-17-19-21-22-23-25-22-(23-24-22)x2-(23-25-22)x2-26-27-(28-27)x5-29-30-31-32-33` |
| **TC-20** | `Index_RazliciteUloge_FiltriraTermine` | `Korisnik, 5 termina, bez filtera` | `2 slobodna buduća termina, 0 zauzetih, prosjek 35` | `1-2-5-6-8-9-11-12-13-14-15-17-19-21-22-(23-25-22)x2-26-27-(28-27)x2-29-30-31-32-33` |
| **TC-21** | `Index_KombinovaniFilteri_VracaFiltriraneTermine` | `Administrator, datumOd=danas+2, datumDo=danas+4, sport=FUDBAL, 5 termina` | `2 filtrirana i sortirana termina, 1 slobodan, 1 zauzet, prosjek 20` | `1-2-3-4-5-11-12-15-16-17-18-19-20-21-22-23-25-22-23-24-22-26-27-(28-27)x2-29-30-31-32-33` |
### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a:**

![Test Runner](dodatak_izvjestaju/Daris_Maksumic/TestRunner.png)

**Screenshot Code Coverage alata:**

![Code Coverage](dodatak_izvjestaju/Daris_Maksumic/CodeCoverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `[BenchmarkDotNet]`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `[06e4310]` | Početno stanje metode | `[1,0357 ms]` | `[ 2,04 MB]` | `[20]` | `[41]` |
| **1. [Jamming]** | `[4c4b4b7]` | `[Dvije foreach petlje koje prolaze kroz istu listu spojene su u jednu petlju koja istovremeno računa broj slobodnih i zauzetih termina te ukupnu cijenu termina.]` | `[1,0327 ms]` | `[2,04 MB]` | `[19]` | `[42]` |
| **2. [Eliminacija dijelova izraza]** | `[2d4bbb5]` | `[Ponovljena provjera korisničkih uloga izračunata je jednom i spremljena u logičku varijablu.]` | `[0,9942 ms]` | `[2,04 MB]` | `[18]` | `[42]` |
| **3. [Minimiziranje rada unutar petlje]** | `[efcc35c]` | `[Broj slobodnih termina sada se računa  izvan petlje oduzimanjem broja zauzetih termina od ukupnog broja termina.]` | `[1,0435 ms]` | `[2,04 MB]` | `[18]` | `[41]` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `[efcc35c]`
 **Kratka analiza (maksimalno 4 rečenice):** `[Primijenjene tehnike code tuninga nisu dovele do dosljednog poboljšanja vremena izvršavanja, dok je alocirana memorija ostala nepromijenjena. Najkraće prosječno vrijeme izvršavanja ostvareno je eliminacijom dijelova izraza. Ciklomatska kompleksnost smanjena je sa 20 na 18 uklanjanjem jedne petlje i ponovljenog logičkog izraza. Indeks održavanja privremeno je porastao na 42, ali se nakon posljednje optimizacije vratio na početnu vrijednost 41.]`

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `[50aa990]`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | `[Extract a routine]` | `[Routine Level Refactorings – Extract a routine]` | `[Filtriranje termina i računanje statistike izdvojeni su u zasebne privatne metode FiltrirajTermine() i PostaviStatistiku().]` |
| **2.** | `[Move a complex boolean expression into a well-named boolean function]` | `[Statement Level Refactorings – Move a complex boolean expression into a well-named boolean function]` | `[Provjera korisničkih uloga izdvojena je u metodu JeObicniKorisnik().]` |
| **3.** | `[Rename a variable with a clearer or more informative name]` | `[Data Level Refactorings – Rename a variable with a clearer or more informative name]` | `[Varijable uloga, termini i lista preimenovane su u obicniKorisnik, terminiUpit i filtriraniTermini.]` |
| **4.** | `[Consolidate duplicate conditional fragments]` | `[Statement Level Refactorings – Consolidate fragments that are duplicated within different parts of a conditional]` | `[Zajednički kod za evidentiranje greške i vraćanje prazne liste objedinjen je u metodi VratiGresku().]` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `[18]` | `[9]` | `[-9]` |
| **Broj linija koda (LOC)** | `[65]` | `[28]` | `[-37]` |
| **Indeks održavanja (MI)** | `[41]` | `[56]` | `[+15]` |
 **Screenshot finalnog stanja Code Metrics alata:**
![Final Code Metrics](dodatak_izvjestaju/Daris_Maksumic/finalCodeMetrics.png)
### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** `[ Refaktoringom je metoda podijeljena na manje, jasno definisane cjeline, čime su poboljšane njena čitljivost, održivost i testabilnost te smanjeno dupliranje koda. Ciklomatska kompleksnost glavne metode smanjena je sa 18 na 9, broj linija koda sa 65 na 28, a indeks održavanja povećan je sa 41 na 56. Uspješnim izvršavanjem svih 21 prethodno definisanih unit testova potvrđeno je da je funkcionalnost obuhvaćena testovima ostala nepromijenjena, što predstavlja osnovni cilj refaktoringa.]`
