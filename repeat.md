# Simulator AFD, note si definitii

Aplicatie desktop pentru desenat, testat si simulat automate finite deterministe (AFD). Include si o mica aplicatie reala, NrAuto, care verifica numere de inmatriculare romanesti.

Acest fisier explica, pas cu pas, ce inseamna fiecare lucru din aplicatie si cum se foloseste.

## Cuprins

1. Pornire
2. Ce este un automat (notiunile de baza)
3. Ecranul principal
4. Tabelul de tranzitii, explicat pe un exemplu
5. Ce este starea-capcana
6. Simulare
7. Teste
8. Intrebari frecvente, pe sleau

## 1. Pornire

Ai nevoie de Windows si de .NET SDK 10 (verifici cu `dotnet --list-sdks`).

Din folderul proiectului:

```
dotnet run --project src/Dfa.App
```

Prima rulare descarca pachetele si poate dura cateva minute.

## 2. Ce este un automat (notiunile de baza)

Un automat este o "masina" care citeste un cuvant, litera cu litera, si la final raspunde DA (acceptat) sau NU (respins). Exemplu: un automat poate spune daca un text este un numar de inmatriculare valid.

Pe parcurs, automatul tine minte doar un lucru: in ce stare se afla. Termenii sunt cei din curs: alfabet, cuvant, cuvant vid, lungime (laboratoarele cu gramatici) si stare, stare initiala, stare finala, tranzitie, δ, stare-capcana, acceptat, respins (proiectul cu automatul finit determinist). Fiecare are mai jos o explicatie pe intelesul oricui. Notiunile folosite de aplicatie:

**Simbol.** Un caracter pe care automatul il poate citi, de exemplu `a`, `b`, `0`, `1`. Numele de simboluri nu inseamna nimic in sine: `a` si `b` sunt doar doua caractere diferite. Poti folosi orice caracter.

**Alfabet Σ.** O multime finita si nevida de simboluri, de exemplu Σ = {a, b}. Pe scurt: lista caracterelor pe care automatul are voie sa le citeasca, ca tastele unei tastaturi. In aplicatie il vezi in tabul Editare, la "Alfabet (Σ)". Daca un cuvant contine un caracter care nu e in alfabet, este respins pe loc. Se noteaza cu litera greceasca Σ (sigma).

**Cuvant.** O secventa finita de simboluri din Σ, de exemplu `abba`. Pe scurt: ce scrii si ii dai automatului sa verifice, caracter dupa caracter. La NrAuto, cuvantul este numarul de inmatriculare scris de tine.

**Cuvantul vid ε.** Cuvantul fara niciun simbol, notat ε (epsilon), cu lungimea 0. Este tot un cuvant: o secventa finita poate avea si zero elemente, ca un sir de caractere gol. In aplicatie il scrii lasand campul gol. Nu are un rezultat fix. Este acceptat doar daca starea initiala este si finala: la "Numar par de a" este acceptat (zero litere `a` este un numar par), iar la "Incepe cu a" este respins. In tabul Teste, un rand primeste OK cand rezultatul automatului coincide cu bifa "Rezultat asteptat" si NU cand difera, iar asta este valabil si pentru randul ε.

**Lungimea |w|.** Numarul de simboluri ale cuvantului w. De exemplu |abba| = 4, iar |ε| = 0. Un automat de acest fel citeste exact |w| simboluri, deci face |w| pasi.

**Stare.** Un cerc pe desen, cu un nume (`q0`, `q1`, `S`, `T3`...). Numele sunt alese de tine si nu conteaza pentru automat. Starea spune "ce am vazut pana acum". De exemplu, intr-un automat care numara literele `a`, o stare poate insemna "am vazut un numar par de a", iar alta "am vazut un numar impar".

**Stare initiala.** Starea in care porneste automatul, inainte sa citeasca ceva. Exista una singura. In desen are o sageata care vine din afara, iar in tabel este marcata cu `->`.

**Stare finala.** O stare in care, daca se termina cuvantul, cuvantul este ACCEPTAT. Pot fi mai multe. In desen este un cerc dublu, iar in tabel este marcata cu `*`.

**Tranzitie.** O sageata de la o stare la alta, cu unul sau mai multe simboluri scrise pe ea. Inseamna: "daca sunt in starea de unde porneste sageata si citesc acest simbol, merg in starea unde ajunge sageata". Intr-un AFD, dintr-o stare exista cel mult o tranzitie pentru fiecare simbol (de aici "determinist": automatul nu are niciodata de ales).

**Clasa de simboluri.** Un nume care inseamna un grup de caractere, ca sa nu desenezi 26 de sageti pentru 26 de litere. De exemplu clasa `L` poate insemna `A-Z` (toate literele mari), iar `C` poate insemna `0-9` (toate cifrele). O tranzitie pe clasa `L` se aplica oricarei litere din grup. Clasele se definesc in Editare, la "Clase de simboluri".

**Cum se decide rezultatul.** Automatul porneste din starea initiala, citeste cuvantul de la stanga la dreapta si la fiecare caracter urmeaza tranzitia potrivita. Apoi:

- Cuvantul este ACCEPTAT daca s-a terminat intr-o stare finala.
- Cuvantul este RESPINS daca s-a terminat intr-o stare care nu e finala, sau daca, la un moment dat, nu exista tranzitie pentru caracterul citit (automatul "se blocheaza"), sau daca are un caracter din afara alfabetului.

**Exemplu: unde se termina cuvantul.** Luam automatul "Numar par de a", in care `q0` este stare finala. Conteaza doar starea in care te afli dupa ce ai citit ultimul caracter, nu starile prin care ai trecut pe drum.

| Cuvant | Starile parcurse | Unde se termina | Rezultat |
|---|---|---|---|
| `aa` | q0, q1, q0 | q0 (finala) | ACCEPTAT |
| `aaa` | q0, q1, q0, q1 | q1 (nefinala) | RESPINS |

La `aaa` ai trecut prin `q0`, care este finala, dupa doua litere. Cuvantul nu s-a terminat acolo, ci a mai venit un `a`, deci rezultatul se decide in `q1`. In aplicatie, ultimul rand din tabelul pasilor arata starea in care s-a terminat cuvantul. Cuvantul vid se termina chiar in starea initiala, deci este acceptat doar daca aceasta este si finala.

### Definitii formale (cum se spun la laborator)

Un automat finit determinist (AFD) este un 5-uplu A = (Q, Σ, δ, q0, F). Fiecare element are mai jos definitia formala si, dedesubt, varianta pe intelesul tuturor.

**Q: multimea starilor.** O multime finita si nevida de stari.
Pe intelesul tuturor: lista tuturor cercurilor de pe desen.

**Σ: alfabetul.** O multime finita si nevida de simboluri.
Pe intelesul tuturor: caracterele pe care automatul are voie sa le citeasca.

**Cuvant peste Σ.** O secventa finita w = c1 c2 ... cn cu fiecare ci din Σ. Lungimea sa este |w| = n. Cuvantul vid ε are |ε| = 0.
Pe intelesul tuturor: un text format numai din caractere ale alfabetului; ε este textul gol.

**δ: functia de tranzitie.** δ : Q × Σ → Q. Pentru o stare q si un simbol c, δ(q, c) este starea in care ajunge automatul. In aplicatie, δ poate lipsi pentru unele perechi (q, c); atunci automatul se blocheaza (automat incomplet).
Pe intelesul tuturor: tabelul care spune "din starea asta, citind simbolul asta, mergi in starea aceea". Este tabelul de tranzitii din tabul Editare.

**q0: starea initiala.** q0 apartine lui Q.
Pe intelesul tuturor: de unde porneste citirea.

**F: multimea starilor finale.** F este inclusa in Q.
Pe intelesul tuturor: starile in care, daca se termina cuvantul, raspunsul este DA.

**Acceptare.** Cuvantul w = c1 ... cn este acceptat daca exista starile p0, p1, ..., pn cu p0 = q0, p(i) = δ(p(i-1), ci) pentru fiecare i, iar pn apartine lui F. Altfel este respins.
Pe intelesul tuturor: pornesti din q0, urmezi cate o sageata pentru fiecare caracter, iar daca la sfarsit esti intr-o stare finala, cuvantul este acceptat.

**Limbajul automatului.** L(A) = multimea cuvintelor acceptate de A.
Pe intelesul tuturor: toate cuvintele pe care automatul le accepta; tabul Teste, butonul "Cele mai scurte cuvinte acceptate", le listeaza pe primele.

**Stare-capcana.** O stare care nu este finala si din care orice simbol duce inapoi in ea insasi: odata intrat, cuvantul nu mai poate fi acceptat.
Pe intelesul tuturor: un "drum fara iesire". Completarea cu stare-capcana face automatul complet: pentru fiecare stare si fiecare simbol exista o tranzitie.

## 3. Ecranul principal

- **Stanga:** panoul cu trei taburi.
  - **Editare:** alfabetul, clasele de simboluri si tabelul de tranzitii.
  - **Simulare:** scrii un cuvant si urmaresti automatul pas cu pas.
  - **Teste:** o lista de cuvinte cu rezultatul asteptat.
- **Dreapta:** panza pe care se vede desenul automatului (stari si sageti). Aici si desenezi.
- **Jos:** bara de stare, cu mesaje si erori (de exemplu "Automatul este deja complet.").
- **Sus:** meniurile Fisier, Exemple, Editare, NrAuto, butoanele Undo si Redo si butonul "Completeaza cu stare-capcana".
- Bara dintre panou si panza se poate trage, ca sa faci panoul mai lat sau mai ingust.

### Desenare pe panza

- **Double-click** pe un loc gol adauga o stare noua.
- **Shift + drag** de la o stare la alta adauga o tranzitie. Aplicatia cere simbolurile, separate prin virgula, de exemplu `a,b`. In loc de un simbol poti scrie numele unei clase, de exemplu `L`.
- **Drag** pe o stare o muta pe panza.
- **Click dreapta pe o stare** deschide meniul ei: Stare initiala, Stare finala, Redenumeste, Sterge.
- **Click** pe o stare sau pe o sageata o selecteaza, iar tasta Delete sterge elementul selectat.
- **Double-click pe o sageata** deschide fereastra in care schimbi simbolurile ei.
- **Undo** (Ctrl+Z) si **Redo** (Ctrl+Y) functioneaza pentru orice modificare.

Sub fiecare stare poate aparea un text mic: descrierea starii, adica ce "stie" automatul cand ajunge acolo (exemplele au descrieri gata scrise).

## 4. Tabelul de tranzitii, explicat pe un exemplu

Tabelul din tabul Editare este aceeasi informatie ca desenul, dar scrisa ca grila. Se noteaza cu δ (delta). Este cea mai rapida cale de a vedea tot automatul dintr-o privire.

Exemplul de mai jos este automatul "Numar de inmatriculare (NrAuto)", din meniul Exemple. Este cel din captura ta.

### Cum se citeste

- **Randurile** sunt starile: `q0`, `q1`, `q2`, `B0`, ..., `T3`.
- **Coloanele** sunt simbolurile alfabetului. Aici sunt trei, si toate sunt clase:
  - `L` = o litera mare, de la A la Z.
  - `C` = o cifra, de la 0 la 9.
  - `_` = un spatiu (caracterul spatiu; este scris `_` doar ca sa se vada in tabel). Atentie: este un semn jos, ca o liniuta, nu o litera. Tabelul nu are nicio coloana sau stare numita `V`; singurele nume din tabel sunt `L`, `C`, `_`, `q`, `B`, `J`, `S` si `T` (ultimele cinci sunt doar inceputuri de nume de stari).
- **Coltul din stanga sus** contine `δ` (delta), numele tabelului. Nu este un simbol al alfabetului.
- **Fiecare celula** spune in ce stare ajungi: "daca sunt in starea de pe rand si citesc simbolul de pe coloana, merg in starea din celula".
- `->` in fata unei stari inseamna ca este starea initiala (`->q0`).
- `*` in fata unei stari inseamna ca este stare finala (`*T3`).
- `-` intr-o celula inseamna **lipsa**: nu exista tranzitie. Aceste celule sunt colorate rosiatic, ca sa se vada golurile. Daca automatul ajunge acolo, cuvantul este respins.
- Click pe o celula deschide o lista cu starile; alegi starea tinta sau `-` ca sa stergi tranzitia. Schimbarea este o singura modificare, pe care o poti anula cu Ctrl+Z.

### Ce face acest automat

Un numar de inmatriculare romanesc arata asa: cod de judet (una sau doua litere), spatiu, una pana la trei cifre, spatiu, trei litere. Exemple: `B 123 ABC`, `CJ 45 XYZ`.

Starile au fost denumite astfel:

- `q0`, `q1`, `q2`: codul de judet. `q0` asteapta prima litera, `q1` a doua litera (sau direct un spatiu, pentru Bucuresti, care are o singura litera), `q2` un spatiu dupa doua litere.
- `B0`, `B1`, `B2`, `B3`: ramura Bucuresti (`B`), unde numarul are 2 sau 3 cifre. Numarul din coada numelui spune cate cifre s-au citit.
- `J0`, `J1`, `J2`: ramura pentru celelalte judete (`J`), unde numarul are exact 2 cifre.
- `S`: starea de dupa al doilea spatiu; urmeaza cele trei litere finale.
- `T1`, `T2`, `T3`: cele trei litere finale. `T3` este starea finala: numarul este complet si valid.

### Exemplu urmarit pe tabel: `CJ 12 ABC`

| Pas | Citesc | Din | Ajung in | De ce |
|---|---|---|---|---|
| 1 | `C` (litera) | q0 | q1 | randul q0, coloana L |
| 2 | `J` (litera) | q1 | q2 | randul q1, coloana L |
| 3 | spatiu | q2 | J0 | randul q2, coloana _ |
| 4 | `1` (cifra) | J0 | J1 | randul J0, coloana C |
| 5 | `2` (cifra) | J1 | J2 | randul J1, coloana C |
| 6 | spatiu | J2 | S | randul J2, coloana _ |
| 7 | `A` | S | T1 | randul S, coloana L |
| 8 | `B` | T1 | T2 | randul T1, coloana L |
| 9 | `C` | T2 | T3 | randul T2, coloana L |

Cuvantul s-a terminat in `T3`, care este finala, deci: ACCEPTAT.

Acum `CJ 123 ABC`: pana la `J2` totul merge la fel, dar a treia cifra cade pe randul `J2`, coloana `C`, care este `-` (lipsa). Automatul se blocheaza si cuvantul este RESPINS. Asa "stie" automatul ca in afara Bucurestiului numarul are doar doua cifre.

## 5. Ce este starea-capcana

Intr-un automat complet, fiecare stare are o tranzitie pentru fiecare simbol din alfabet. Cand desenezi, de obicei lasi goluri (celulele `-` din tabel), pentru ca sunt multe cazuri "gresite" si ar fi obositor sa le desenezi pe toate.

**Starea-capcana** este o stare in care intri cand cuvantul a devenit sigur gresit, si din care nu mai poti iesi: toate tranzitiile ei se intorc in ea insasi, iar ea nu este finala. Orice ai citi dupa aceea, ramai acolo si cuvantul este respins la final.

Aplicatia o poate adauga automat: meniul **Editare**, "Completeaza cu stare-capcana" (sau butonul cu acelasi nume din bara de sus). Ce se intampla:

1. Se adauga o stare noua numita `capcana`, in dreapta desenului.
2. Toate celulele lipsa din tabel (`-`) primesc tranzitie spre `capcana`.
3. `capcana` primeste tranzitii spre ea insasi pe toate simbolurile.

Rezultatul este un automat **complet**, adica fara goluri. Rezultatul cuvintelor nu se schimba: un cuvant care era respins ramane respins, doar ca acum este respins pentru ca ajunge in starea-capcana, nu pentru ca se blocheaza. Avantajul este ca desenul respecta definitia clasica a unui AFD si ca nu mai ai tranzitii lipsa.

Daca automatul nu are niciun gol, aplicatia afiseaza "Automatul este deja complet."

## 6. Simulare

In tabul Simulare:

1. Scrie un cuvant in camp (gol inseamna cuvantul vid) si apasa **Porneste**.
2. Sub camp apare **banda de intrare**: cate o casuta pentru fiecare caracter, cu un cursor care arata urmatorul caracter de citit.
3. **Pas inainte** citeste un caracter si muta automatul in starea urmatoare. **Pas inapoi** se intoarce un pas. **Pana la final** ruleaza tot cuvantul dintr-o data.
4. **Play** ruleaza automat, pas cu pas, iar **Pauza** opreste rularea. **Pauza intre pasi** regleaza viteza (in milisecunde).
5. Pe panza, **starea curenta** este incercuita si ultima sageata folosita este mai groasa.
6. **Tabelul pasilor** listeaza fiecare pas: Pas, Citit, Clasa (apare doar daca automatul are clase), Rest (ce a mai ramas de citit din cuvant) si Stare. Randul 0 este configuratia de inceput.
7. La final apare rezultatul: **ACCEPTAT** sau **RESPINS**, cu motivul, de exemplu "RESPINS: din J2 nu exista tranzitie pe '1' (pozitia 7)."
8. **Reset** o ia de la capat.
9. **Ghiceste:** bifeaza optiunea; inainte de fiecare pas trebuie sa dai click pe panza pe starea in care crezi ca merge automatul. Aplicatia spune daca ai nimerit si numara scorul. Este un mod bun de exersat.

Daca modifici automatul in timpul simularii, simularea se opreste si se reseteaza.

## 7. Teste

In tabul Teste pastrezi o lista de cuvinte cu rezultatul pe care il astepti, ca sa verifici automatul dintr-o singura apasare.

1. **Adauga** pune un rand nou.
2. Scrie cuvantul si bifeaza coloana "Rezultat asteptat" daca automatul ar trebui sa-l accepte.
3. **Ruleaza testele** verifica toate randurile. Fiecare rand primeste OK (rezultatul a fost cel asteptat) sau NU (a fost altul), iar jos vezi cate sunt corecte.
4. **Cele mai scurte cuvinte acceptate** listeaza cateva cuvinte pe care automatul le accepta; este util ca sa vezi ce limbaj a ajuns sa recunoasca desenul tau. Cuvantul vid apare ca ε.

Lista de teste se salveaza in acelasi fisier cu automatul.

## 8. Intrebari frecvente, pe sleau

Raspunsurile de aici nu folosesc limbajul din curs, ci cum le-ai spune unui prieten.

**De ce este cuvantul gol (ε) acceptat?**
Nu este acceptat intotdeauna: depinde de automat. Gandeste-te la un portar care numara cate persoane au intrat. Daca nu a intrat nimeni, ce raspunde la "au intrat un numar par de persoane?" Raspunde DA, pentru ca zero este numar par. La fel, la "Numar par de a", cuvantul gol are zero litere `a`, deci este acceptat. La "Incepe cu a" nu a fost citita nicio litera, deci conditia nu e indeplinita si cuvantul gol este respins.
Regula tehnica este simpla: cuvantul gol nu citeste nimic, deci ramane in starea initiala. Daca starea initiala este si finala, este acceptat; daca nu, este respins. Asa ca `ε` primeste OK in lista de teste doar daca bifa "Rezultat asteptat" corespunde starii initiale. Nu exista un "ar trebui" valabil pentru toate automatele.

**Cum scriu cuvantul gol in aplicatie?**
Lasi campul gol si apesi Play sau "Pana la final". In lista de teste, un rand cu campul gol este cuvantul gol si apare scris ε.

**Ce inseamna OK si NU in tabul Teste?**
OK inseamna ca automatul a raspuns exact ce ai bifat tu. NU inseamna ca a raspuns altfel. NU nu spune ca automatul e stricat: poate ai bifat gresit tu. Daca la `a` ai bifat "acceptat" si automatul il respinge, primesti NU si te uiti cine are dreptate.

**Care e diferenta dintre "respins" si "blocat"?**
Respins este rezultatul. Blocat este un motiv: automatul a citit o litera pentru care starea in care se afla nu are sageata. Un cuvant se poate respinge si fara blocare: ajunge la sfarsit, dar intr-o stare care nu e finala.

**La ce foloseste stare-capcana, daca nu duce nicaieri?**
Face automatul complet: din orice stare, pentru orice litera, exista o sageata. Atunci nu mai exista blocari, iar toate cuvintele gresite ajung intr-un loc clar. De aceea sagetile spre ea sunt desenate subtire si intrerupte: sunt multe si nu trebuie sa te incurce.

**Ce este starea in care esti, mai exact?**
Un fel de memorie scurta. Automatul nu tine minte cuvantul, doar o informatie, de exemplu "pana acum am vazut un numar impar de a". Starea este chiar acea informatie.

**De ce nu pot avea doua sageti cu aceeasi litera din aceeasi stare?**
Pentru ca automatul ar trebui sa aleaga si nu ar sti incotro. "Determinist" inseamna ca nu alege niciodata: pentru o stare si o litera exista cel mult un drum.

**Pot avea mai multe stari finale? Dar mai multe initiale?**
Finale, cate vrei: sunt toate starile in care un cuvant este bun daca se termina acolo. Initiala, una singura: de acolo porneste orice cuvant.

**Ce se intampla daca scriu o litera care nu e in alfabet?**
Cuvantul este respins pe loc, cu mesajul ca litera nu apartine alfabetului. Daca vrei s-o accepti, adaug-o la Alfabet in tabul Editare.

**Ce sunt clasele de simboluri, pe scurt?**
O scurtatura. In loc sa desenezi cate o sageata pentru fiecare cifra de la 0 la 9, spui "clasa C inseamna orice cifra" si desenezi o singura sageata.

**Ce fac Undo si Redo?**
Undo anuleaza ultima modificare (de exemplu o stare adaugata), iar Redo o pune la loc. Merg si cu Ctrl+Z si Ctrl+Y.

**De ce se opreste simularea cand schimb automatul?**
Pentru ca pasii deja facuti nu mai corespund desenului nou. Apesi Reset si o iei de la inceput.

**Cum stiu daca automatul meu este corect?**
Scrie in tabul Teste cateva cuvinte care ar trebui acceptate si cateva care ar trebui respinse, inclusiv cuvantul gol si cuvinte cu o litera in plus sau in minus. Daca toate sunt OK, automatul face ce vrei. Butonul "Cele mai scurte cuvinte acceptate" te ajuta sa vezi ce a invatat sa accepte desenul tau.

## Tabel de executie pentru doua cuvinte (automatul de numere de inmatriculare)

In tabel, `L` = orice litera in afara de B, `C` = cifra, `_` = spatiul. Se citeste: din starea curenta, pe simbolul citit, se ajunge in starea urmatoare.

**Cuvantul `B 12 ABC`**

| Pas | Stare | Citit | Simbol | Urmatoarea stare |
|---|---|---|---|---|
| 1 | q0 | B | B | q1 |
| 2 | q1 | (spatiu) | _ | B0 |
| 3 | B0 | 1 | C | B1 |
| 4 | B1 | 2 | C | B2 |
| 5 | B2 | (spatiu) | _ | S |
| 6 | S | A | L | T1 |
| 7 | T1 | B | B | T2 |
| 8 | T2 | C | L | T3 |

Se termina in T3, stare finala: **acceptat**.

**Cuvantul `CJ 12 ABC`**

| Pas | Stare | Citit | Simbol | Urmatoarea stare |
|---|---|---|---|---|
| 1 | q0 | C | L | q3 |
| 2 | q3 | J | L | q2 |
| 3 | q2 | (spatiu) | _ | J0 |
| 4 | J0 | 1 | C | J1 |
| 5 | J1 | 2 | C | J2 |
| 6 | J2 | (spatiu) | _ | S |
| 7 | S | A | L | T1 |
| 8 | T1 | B | B | T2 |
| 9 | T2 | C | L | T3 |

Se termina in T3, stare finala: **acceptat**.
