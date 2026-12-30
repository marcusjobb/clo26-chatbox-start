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
| P1 | 2026-12-17 | Krångel | Martin | Testet `Parse_ResponseEmpty_ThrowsChatException` föll fast parsern var rätt. Det stod `"contect"` i stället för `"content"` i `openrouter_empty_content.json`, och filnamnet hade samma stavfel först. | Testet ska bli grönt när parsern hanterar tomt svar | löst | Rättade stavningen i testfilen och filnamnet, branch `feature/us-2-felformer` | `Parse_ResponseEmpty_ThrowsChatException` |
| P2 | 2026-12-17 | Krångel | Martin | David's US-1 och min US-2 ändrade båda `OpenRouterResponseParser.cs`. `git pull origin main` stoppades av ändringar som inte var committade. | Att kunna hämta `main` | löst | Committade mina tester, väntade tills PR #6 var mergad och slog ihop våra ändringar i `Parse` | Alla 19 tester gröna efter merge |
| P3  | 2026-12-17 | Krångel  | David       | Bygget föll med flera fel (CS0246 och CS0103) när jag skrev US-6. Alla berodde på att `using Chatbox.Chat;` saknades.                                                                                                                                       | Att koden bygger.                    | löst   | La till using-raden, PR #36                                                                                              |                                  |
| P4 | 2026-12-17 | Krångel | Raman | 1. Martin och jag fyllde i `BACKLOG.md` på varsin branch. 2. Filerna blev olika: hans var mallen med bara US-2 ifylld, min hade alla stories. De gick inte att slå ihop rakt av. | En enda `BACKLOG.md` med alla stories | löst | Min version blev basen. Jag la in Martins US-2 och tog bort mallens instruktioner. En person samlar nu filen |
| P5 | 2026-12-27 | Quirk | Raman | En `// TODO slice 4`-kommentar från mallen låg kvar i `ChatSessionTests.cs` efter att US-4 var klar. Jag hittade den med `grep -rn "TODO" src tests`. | Inga TODO kvar i koden | löst | Jag tog bort raden i en commit i PR #33 | `grep -rn "TODO" src tests` ska vara tom |
**Test som skyddar:** när ni fixat en bugg ska ett test bevisa att den inte kommer tillbaka. Skriv testets namn här.

## Sammanfattning (fylls i på slutet)

- Antal ärenden totalt, och hur många lösta:
- Vilka accepterade ni, och varför?
- Vad tog längst tid, och vad skulle ni göra annorlunda nästa gång?
