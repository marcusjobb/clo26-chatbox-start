# Rapport: Tomtens automagiska chatbox

> **Gruppens** rapport. Den ligger i repots rot, heter exakt `RAPPORT.md` och följer med i zippen. Fyll i den under arbetet, inte bara på slutet.
> Reflektionen (`<förnamn>-reflektion.md`) är något annat: den är individuell och privat. Rapporten beskriver gruppens arbete och resultat.

**Grupp:** (som i `GRUPP.md`)
**Repo:** (namnet på er fork, till exempel `clo26-chatbox-grupp3`)
**Datum:**

---

## 1. Sammanfattning

Tre till fem meningar: vad bygger ni, vad fungerar, vad fungerar inte än?

>

## 2. Testrapport

| Område | Antal tester | Vad de bevisar | Mock, fake eller sparat svar |
|--------|--------------|----------------|-------------------------------|
| Parser (OpenRouter) | | | |
| `ChatSession` (historik) | | | |
| `ChatSession` (inbakade fakta och tomteprompt) | | | |
| Fel (nyckel, kredit, gräns, tomt svar) | | | |
| (era egna) | | | |

- **Kör `dotnet test`. Resultat:** (antal gröna, röda, hoppade över)
- **Vad testar ni inte, och varför?** (till exempel vad AI:n svarar)
- **Ett test som hittade ett fel:** vad var felet, och när hittade ni det?

>

## 3. Testtäckning (VG)

- **Kommando och resultat:** `dotnet test --collect:"XPlat Code Coverage"`
- **Vad såg ni, och vad ändrade ni efter det?**

>

## 4. Automatisering (VG)

Länk till körningen i GitHub Actions och vad som händer när ett test faller.

>

## 5. Scrum och Git

Detaljer finns i `SCRUM.md`. Här sammanfattar ni.

**Roller:** (vem hade vilken roll i sprint 1 och sprint 2)

| Sprint | Mål | Klart | Estimerat mot faktiskt | Det vi ändrade efteråt |
|--------|-----|-------|------------------------|------------------------|
| 1 | | | | |
| 2 | | | | |

- **Daily scrum:** hur ofta höll ni den, och vad hjälpte den med? Vilka hinder kom fram?
- **Git:** hur fungerade feature-brancher och PR:er? Hur snabbt mergades de? Hände det att en branch blev gammal, och vad gjorde ni då?
- **Hur funkade Scrum jämfört med hur ni brukar jobba?**
- **Vad hjälpte, och vad var bara administration?**
- **Vad hade ni gjort annorlunda?** (VG: vad hade kunnat göras effektivare?)

>

## 6. Beslut

Minst tre beslut ni tog tillsammans, och varför. Till exempel: vad händer när svaret slutar mitt i, hur lång får historiken vara, vilken leverantör valde ni.

| Beslut | Alternativ | Varför |
|--------|------------|--------|
|Visa inte om vi bara får halva texten för användaren|Visa halva texten för användaren|Halvt svar kan tolkas som ett färdigt svar av användaren|

## 7. Data och GDPR

Vad skickas till leverantören? Sparas något, och var? Varför är det okej? Vad hade varit fel att skicka?

>

## 8. Vem gjorde vad

Se `GRUPP.md`. Skriv här om något inte syns i git.

>

## 9. AI-deklaration

| Verktyg | Del av arbetet | Vad ändrades av oss |
|---------|----------------|---------------------|
| | | |

Använde ni ingen AI: skriv det.
