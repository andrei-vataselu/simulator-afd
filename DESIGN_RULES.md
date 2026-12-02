# Reguli de design

Tot ce tine de aspect se schimba in `src/Dfa.App/Themes`. Nu pune culori, fonturi sau dimensiuni direct in ecrane.

## Fisiere

- `Tokens.axaml`: culorile de baza (Stone pentru tema luminoasa, Coal pentru cea intunecata, Petrol si Sky pentru accent), apoi culorile cu rol (`Brush.*`), fonturile, razele colturilor si marimile.
- `Styles.axaml`: culorile folosite de desen si de banda de intrare (stare curenta, acceptata, respinsa, ultima tranzitie, celula lipsa).
- `Controls.axaml`: stilurile controalelor.

## Reguli

- Ecranele folosesc doar `DynamicResource` cu chei `Brush.*`, `Font.*`, `Radius.*`, `Size.*`, `Gap.*`. Astfel tema luminoasa si cea intunecata merg fara cod in plus.
- Accentul este albastru petrol. Verdele si rosul inseamna doar acceptat si respins.
- Un rezultat nu se arata niciodata doar prin culoare: foloseste si text (ACCEPTAT, RESPINS, OK, NU) sau grosimea liniei.
- Fiecare control are nume pentru cititoarele de ecran (`AutomationProperties.Name`) si un indicator de focus vizibil.
- Textul are contrast suficient pe ambele teme.
- Fara simboluri decorative in text. Interfata este in romana, fara diacritice.
