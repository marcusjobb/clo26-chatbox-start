# Backlog

Marcus är Product Owner. Ni skriver user stories, estimerar och tar dem i prioritetsordning. En story i taget.

## Stories

| ID | Story | Estimat | Status | Sprint | Ansvarig |
|----|-------|---------|--------|--------|----------|
| US-1 | Begripliga felmeddelanden när leverantören svarar med fel (401, 402, 429, 400) | 4 timmar | Klar | 1 | David |
| US-2 | Besked när svaret är trasigt eller avbryts mitt i | 4 timmar | Klar | 1 | Martin |
| US-3 | Tomten minns samtalet | 4 timmar | Att göra | 1 | Anton |
| US-4 | Tomten kan fakta om verkstaden från start | 3 timmar | Att göra | 2 | [tilldelas i sprint 2] |
| US-5 | Tomten svarar elfiskt och vänligt | 2 timmar | Att göra | 2 | [tilldelas i sprint 2] |
| US-6 | Starta ett nytt samtal | 2 timmar | Att göra | 2 | [tilldelas i sprint 2] |

(Status: Att göra, Pågår, Klar.)

## Sprint 1

### US-1: Begripliga felmeddelanden
Som användare vill jag få ett begripligt felmeddelande när leverantören svarar med fel, så att appen inte kraschar och jag förstår vad som hänt.
Estimat: 4 timmar     Status: Klar     Sprint: 1     Ansvarig: David

Acceptanskriterier (Gherkin):

```gherkin
Scenario: Fel nyckel (401)
  Given en leverantör som svarar 401
  When svaret tolkas
  Then kastas ChatException med ett felmeddelande om fel API-nyckel
  And statuskoden 401 sparas

Scenario: Slut på kredit (402)
  Given en leverantör som svarar 402
  When svaret tolkas
  Then kastas ChatException med ett felmeddelande om att krediten är slut
  And statuskoden 402 sparas

Scenario: För många anrop (429)
  Given en leverantör som svarar 429
  When svaret tolkas
  Then kastas ChatException med ett felmeddelande om att vänta och försöka igen
  And statuskoden 429 sparas

Scenario: Fel i förfrågan (400)
  Given en leverantör som svarar 400
  When svaret tolkas
  Then kastas ChatException med ett felmeddelande om att förfrågan nekades
  And statuskoden 400 sparas
```

### US-2: Besked när svaret är trasigt eller avbryts mitt i
Som användare vill jag få besked när svaret är trasigt eller avbryts mitt i, så att jag inte tror att en halv text är ett färdigt svar.
Estimat: 4 timmar     Status: Klar     Sprint: 1     Ansvarig: Martin

Acceptanskriterier (Gherkin):

```gherkin
Scenario: Fel trots att leverantören svarar 200
  Given ett svar med status 200 som innehåller ett error-fält
  When svaret tolkas
  Then kastas ChatException och ingen tom text visas

Scenario: Svaret avbryts mitt i
  Given ett svar där finish_reason är "error"
  When svaret tolkas
  Then kastas ChatException med besked om att svaret avbröts mitt i
  And halva texten visas inte som ett färdigt svar

Scenario: Svaret är inte JSON
  Given ett svar som inte är giltig JSON
  When svaret tolkas
  Then kastas ChatException med besked om att svaret inte gick att läsa
  And appen kraschar inte med ett rått JSON-fel

Scenario: Svaret saknar text
  Given ett svar där innehållet är tomt eller bara blanksteg
  When svaret tolkas
  Then kastas ChatException med besked om att svaret var tomt
```

### US-3: Tomten minns samtalet
Som användare vill jag att tomten minns det jag sagt tidigare i samtalet, så att jag inte behöver upprepa mig.
Estimat: 4 timmar     Status: Att göra     Sprint: 1     Ansvarig: Anton

Acceptanskriterier (Gherkin):

```gherkin
Scenario: Tomten minns mitt namn
  Given jag har sagt "Jag heter Kim" och fått ett svar
  When jag frågar "Vad heter jag?"
  Then skickas hela samtalet med till leverantören

Scenario: Första frågan har ingen historik
  Given ett nytt samtal
  When jag ställer min första fråga
  Then skickas bara den frågan

Scenario: Svaren sparas i rätt ordning
  Given jag har ställt två frågor och fått två svar
  When jag ställer en tredje fråga
  Then skickas frågor och svar i den ordning de kom
```

## Sprint 2

### US-4: Tomten kan fakta om verkstaden från start
Som användare vill jag att tomten kan fakta om verkstaden utan att jag behöver berätta dem, så att svaren känns äkta.
Estimat: 3 timmar     Status: Att göra     Sprint: 2     Ansvarig: [tilldelas i sprint 2]

Acceptanskriterier (Gherkin):

```gherkin
Scenario: Tomten kan renarnas namn
  Given ett nytt samtal
  When jag frågar vad tomtens renar heter
  Then skickas faktan om renarna med till leverantören från start

Scenario: Faktan finns med i varje samtal
  Given ett nytt samtal
  When jag ställer en valfri fråga
  Then innehåller det som skickas de inbakade faktan
```

### US-5: Tomten svarar elfiskt och vänligt
Som användare vill jag att tomten svarar som en tomte, elfiskt, vänligt och med lite jul, så att samtalet blir roligt.
Estimat: 2 timmar     Status: Att göra     Sprint: 2     Ansvarig: [tilldelas i sprint 2]

Acceptanskriterier (Gherkin):

```gherkin
Scenario: Tomteprompten skickas med
  Given ett nytt samtal
  When jag ställer en fråga
  Then innehåller det som skickas en instruktion om att svara som tomten

Scenario: Prompten ligger bara en gång först
  Given ett samtal med flera frågor
  When jag ställer en ny fråga
  Then finns instruktionen först i det som skickas, och inte upprepad
```

### US-6: Starta ett nytt samtal
Som användare vill jag kunna starta ett nytt samtal, så att tomten glömmer det gamla.
Estimat: 2 timmar     Status: Att göra     Sprint: 2     Ansvarig: [tilldelas i sprint 2]

Acceptanskriterier (Gherkin):

```gherkin
Scenario: Historiken töms
  Given ett samtal där jag har sagt "Jag heter Kim"
  When jag startar ett nytt samtal
  Then skickas ingenting om Kim med i nästa fråga

Scenario: Tomtens startfakta finns kvar
  Given jag har startat ett nytt samtal
  When jag ställer en fråga
  Then finns tomteprompten och de inbakade faktan fortfarande med
```

## Sprintar

| Sprint | Datum | Vad blev klart | Vad lärde vi oss | Estimerat mot faktiskt |
|--------|-------|----------------|------------------|------------------------|
| 1 | 14-18 dec | [fylls i fre 18 dec] | [fylls i fre 18 dec] | [fylls i fre 18 dec] |
| 2 | 21 dec-3 jan | [fylls i mån 4 jan] | [fylls i mån 4 jan] | [fylls i mån 4 jan] |

## Beslut och öppna frågor

- Våra första US-2 och US-3 handlade om `OneMinAiResponseParser` och `OllamaResponseParser`. De var redan färdiga och testade, så vi ersatte dem med slice 1 (fel trots 200 och fel mitt i svaret) och slice 3 (historiken) innan arbetet började.
- Öppen fråga till US-2: ska användaren se halva texten med en varning, eller bara få besked att svaret avbröts? Beslutet och motiveringen skrivs i `RAPPORT.md`.
- Estimaten är första gissningar. Vi jämför mot faktisk tid vid sprintreviewen.
