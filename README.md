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
- **NrAuto** (meniul NrAuto): scrii un numar (codul de judet trebuie sa fie unul real) de inmatriculare si vezi in timp real in ce stare este automatul; butonul "Arata automatul" deschide simulatorul pe acelasi cuvant.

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
