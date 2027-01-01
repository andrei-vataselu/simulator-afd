# Simulator AFD

Aplicatie desktop (Avalonia, .NET 10) pentru desenat, testat si simulat automate finite deterministe. Include si o mica aplicatie reala, **NrAuto**, care verifica numere de inmatriculare romanesti folosind un AFD.

## Pornire

Cerinte: Windows si .NET SDK 10.

```
dotnet run --project src/Dfa.App
```

## Ce poate face

- Desenezi automatul pe panza (stari, tranzitii, stare initiala si finale) sau il scrii in tabelul de tranzitii.
- Verifici automatul: stari inaccesibile, tranzitii lipsa, nedeterminism; il completezi cu stare-capcana.
- Simulezi un cuvant pas cu pas, cu explicatia fiecarui pas, sau il rulezi direct pana la capat.
- Pastrezi o lista de cuvinte de test cu rezultatul asteptat si le rulezi toate deodata; generezi cele mai scurte cuvinte acceptate.
- Undo / Redo, salvare si incarcare in format JSON, exemple gata facute (meniul Exemple).
- **NrAuto** (meniul NrAuto): scrii un numar de inmatriculare si vezi in timp real in ce stare este automatul; butonul "Arata automatul" deschide simulatorul pe acelasi cuvant.

## Formatul acceptat de NrAuto

Un numar are trei parti, separate prin cate un spatiu: codul judetului, cifrele si 3 litere.

| Exemplu | Rezultat | De ce |
|---|---|---|
| `B 12 ABC` | acceptat | Bucuresti, 2 cifre |
| `B 123 ABC` | acceptat | Bucuresti, 3 cifre |
| `CJ 12 ABC` | acceptat | judet din 2 litere, 2 cifre |
| `CJ 123 ABC` | respins | 3 cifre sunt permise doar pentru B |
| `A 12 ABC` | respins | o singura litera este permisa doar pentru B |
| `CJ12ABC` | respins | lipsesc spatiile |
| `cj 12 abc` | respins | se folosesc doar litere mari |

Automatul verifica doar formatul, nu si daca judetul exista: `XY 12 ABC` este acceptat.

## Structura

| Folder | Continut |
|---|---|
| `src/Dfa.Core` | Modelul AFD, simularea, validarea, generatorul de cuvinte, serializarea JSON, exemplele. Fara dependenta de interfata. |
| `src/Dfa.App` | Interfata Avalonia (MVVM): fereastra principala, panza, tabele, ecranul NrAuto. |
| `tests/Dfa.Tests` | Teste xUnit pentru Core si pentru interfata (headless). |

## Teste si acoperire

```
dotnet test tests/Dfa.Tests --settings tests/Dfa.Tests/coverage.runsettings --collect:"XPlat Code Coverage"
```

Raportul de acoperire (cobertura) apare in `tests/Dfa.Tests/TestResults/`. Acoperirea se masoara pe `Dfa.Core`.

## Contributii

| Student | Partea realizata |
|---|---|
| Andrei Vataselu | Nucleul `Dfa.Core`: modelul automatului, simularea pas cu pas, validarea, generarea cuvintelor, serializarea JSON; testele pentru Core si masurarea acoperirii. |
| Stanciu Iustin-Mihai | Editorul din `Dfa.App`: panza cu stari si tranzitii, tabelul de tranzitii, Undo / Redo, fereastra principala si temele; exemplele predefinite din meniul Exemple. |
| Sincaru Nicola-Diana | Aplicatia reala NrAuto (automatul pentru numere de inmatriculare, exemplele JSON si cuvintele de test), simulatorul din interfata si raportul. |
