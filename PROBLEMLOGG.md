# Problemlogg

> Allt som krånglar ska in här, även det som verkar litet: fel, glitchar, konstiga saker och verktygsproblem som tog tid att lösa.
> Den som hittar något skriver in det. Den som fixar det skriver in hur det löstes, och i vilken commit eller PR. Ingen fix är klar förrän den står här.
> Filen ligger i repots rot, heter `PROBLEMLOGG.md` och följer med i zippen. Ett kort svar är bättre än ingen logg.

## Typer

- **Bugg:** något som är fel enligt kraven.
- **Glitch:** något som bara händer ibland (till exempel att OpenRouters gratismodell ibland ger 429).
- **Quirk:** något som fungerar men oväntat.
- **Krångel:** verktyg, installation, nyckel, Git, miljö. Även sådant som inte är kodens fel men tog tid.

## Ärenden

Numrera i ordning: `P1`, `P2`, `P3`.

| ID | Datum | Typ | Vem hittade | Vad hände (steg för steg) | Förväntat | Status | Hur löstes det (commit eller PR) | Test som skyddar |
|----|-------|-----|-------------|---------------------------|-----------|--------|----------------------------------|------------------|
| P1 | 2026-12-18 | Bugg | Max | OpenRouter-parsern gav inte ett begripligt fel för alla felformer; tomt innehåll kunde bli ett tomt svar och ogiltig JSON gav `JsonReaderException`. | Felaktiga svar ska ge `ChatException` med ett begripligt meddelande, inte ett tomt svar eller ett rått parserfel. | Löst | Felobjekt och avbrutna svar översätts till `ChatException`; ogiltig JSON fångas och tom text avvisas. Ändringen är på `slice1`; komplettera med commit eller PR när den finns. | `Parse_ChatGenerationFailed_ThrowsChatExceptionWithTheMessage`; `Parse_NotJson_ThrowsChatException`; `Parse_EmptyText_ThrowsChatExceptionWithTheMessage` |

**Test som skyddar:** när ni fixat en bugg ska ett test bevisa att den inte kommer tillbaka. Skriv testets namn här.

## Sammanfattning (fylls i på slutet)

- Antal ärenden totalt, och hur många lösta:
- Vilka accepterade ni, och varför?
- Vad tog längst tid, och vad skulle ni göra annorlunda nästa gång?
