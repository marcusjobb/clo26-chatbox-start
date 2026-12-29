# Backlog

Marcus är Product Owner. Ni skriver user stories, estimerar och tar dem i prioritetsordning. En story i taget.

## Stories

| ID | Story | Estimat | Status | Sprint | Ansvarig |
|----|-------|---------|--------|--------|----------|
| US-1 | Begripliga felmeddelanden när leverantören svarar med fel (401, 402, 429, 400) | 4 timmar | Klar | 1 | David |
| US-2 | Besked när svaret är trasigt eller avbryts mitt i | 4 timmar | Klar | 1 | Martin |
| US-3 | Tomten minns samtalet | 4 timmar | Klar | 1 | Anton |
| US-4 | Tomten kan fakta om verkstaden från start | 2 timmar | Att göra | 2 | |
| US-5 | Tomten pratar elfiskt | 2 timmar | Klar | 2 | David |
| US-6 | Starta ett nytt samtal | 2 timmar | Klar | 2 | David|
| US-7 | Inget krasch när svaret saknar choices | 2 timmar | Att göra | 2 | |

(Status: Att göra, Pågår, Klar.)

## Sprint 1

### US-1: Begripliga felmeddelanden
Som användare vill jag få ett begripligt felmeddelande när leverantören svarar med fel, så att appen inte kraschar och jag förstår vad som hänt.
Estimat: 4 timmar     Status: Klar     Sprint: 1     Ansvarig: David

Acceptanskriterier (Gherkin):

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

### US-2: Besked när svaret är trasigt eller avbryts mitt i
Som användare vill jag få besked när svaret är trasigt eller avbryts mitt i, så att jag inte tror att en halv text är ett färdigt svar.
Estimat: 4 timmar     Status: Klar     Sprint: 1     Ansvarig: Martin

Acceptanskriterier (Gherkin):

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

### US-3: Tomten minns samtalet
Som användare vill jag att tomten minns det jag sagt tidigare i samtalet, så att jag inte behöver upprepa mig.
Estimat: 4 timmar     Status: Klar     Sprint: 1     Ansvarig: Anton

Acceptanskriterier (Gherkin):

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

## Sprint 2

### US-4: Tomten kan fakta om verkstaden från start
Som användare vill jag att tomten redan kan fakta om verkstaden (till exempel renarnas namn), så att jag får rätt svar direkt.
Estimat: 2 timmar     Status: Att göra     Sprint: 2     Ansvarig:

Acceptanskriterier (Gherkin):

Scenario: Tomten kan fakta redan vid första frågan
  Given ett nytt samtal
  When jag ställer min första fråga
  Then skickas fakta om verkstaden med före frågan

Scenario: Fakta ligger efter tomteprompten
  Given ett nytt samtal
  When jag ställer min första fråga
  Then är första meddelandet tomteprompten
  And sedan kommer fakta om verkstaden
  And sist kommer min fråga

Scenario: Fakta skickas bara en gång
  Given jag har ställt två frågor och fått två svar
  When jag ställer en tredje fråga
  Then finns fakta om verkstaden bara en gång, i början

Scenario: Inga personuppgifter i fakta
  Given faktan om verkstaden
  Then innehåller den inga namn på riktiga personer, adresser, e-post eller telefonnummer

### US-5: Tomten pratar elfiskt
Som användare vill jag att tomten pratar elfiskt, så att det känns juligt.
Estimat: 2 timmar     Status: Klar     Sprint: 2     Ansvarig: David

Acceptanskriterier (Gherkin):

Scenario: Tomteprompten skickas först vid första frågan
  Given ett nytt samtal
  When jag ställer min första fråga
  Then är första meddelandet en systemprompt som säger åt AI:n att svara som tomten

Scenario: Tomteprompten ligger kvar först senare i samtalet
  Given jag har ställt en fråga och fått ett svar
  When jag ställer en andra fråga
  Then är första meddelandet fortfarande tomteprompten
  And den finns bara en gång

### US-6: Starta ett nytt samtal
Som användare vill jag kunna börja om, så att tomten glömmer det vi pratat om.
Estimat: 2 timmar     Status: Klar     Sprint: 2     Ansvarig: David

Acceptanskriterier (Gherkin):

Scenario: Tomten glömmer det gamla samtalet
  Given jag har sagt "Jag heter Kim" och fått ett svar
  When jag startar ett nytt samtal
  And frågar "Vad heter jag?"
  Then skickas bara startmeddelandena och den nya frågan

Scenario: Tomteprompt och fakta finns kvar efter nytt samtal
  Given jag har startat ett nytt samtal
  When jag ställer en fråga
  Then ligger tomteprompten och fakta om verkstaden fortfarande först

Scenario: Kommandot "nytt" i konsolen
  Given appen är igång och jag har pratat med tomten
  When jag skriver "nytt"
  Then säger appen att ett nytt samtal har börjat
  And "nytt" skickas inte till leverantören som en fråga

### US-7: Inget krasch när svaret saknar choices
Som användare vill jag få ett begripligt felmeddelande även när svaret saknar innehåll, så att appen inte kraschar.
Estimat: 2 timmar     Status: Att göra     Sprint: 2     Ansvarig:

Acceptanskriterier (Gherkin):

Scenario: Svaret saknar choices
  Given ett svar med status 200 som varken har error eller choices
  When svaret tolkas
  Then kastas ChatException med ett begripligt felmeddelande
  And appen kraschar inte med KeyNotFoundException

Scenario: Listan choices är tom
  Given ett svar med status 200 där choices är en tom lista
  When svaret tolkas
  Then kastas ChatException med ett begripligt felmeddelande
  And appen kraschar inte med IndexOutOfRangeException

Scenario: finish_reason saknas
  Given ett svar med status 200 där texten finns men finish_reason saknas
  When svaret tolkas
  Then visas texten som ett vanligt svar
  And appen kraschar inte med KeyNotFoundException

## Sprintar

| Sprint | Datum | Vad blev klart | Vad lärde vi oss | Estimerat mot faktiskt |
|--------|-------|----------------|------------------|------------------------|
| 1 | 14-18 dec | [fylls i fre 18 dec] | [fylls i fre 18 dec] | [fylls i fre 18 dec] |
| 2 | 21 dec-3 jan | [fylls i mån 4 jan] | [fylls i mån 4 jan] | [fylls i mån 4 jan] |

## Beslut och öppna frågor

- Våra första US-2 och US-3 handlade om `OneMinAiResponseParser` och `OllamaResponseParser`. De var redan färdiga och testade, så vi ersatte dem med slice 1 (fel trots 200 och fel mitt i svaret) och slice 3 (historiken) innan arbetet började.
- Öppen fråga till US-2: ska användaren se halva texten med en varning, eller bara få besked att svaret avbröts? Beslutet och motiveringen skrivs i `RAPPORT.md`.
- Estimaten är första gissningar. Vi jämför mot faktisk tid vid sprintreviewen.
- Sprint 2: US-4, US-5 och US-6 är slice 4, 5 och 6. US-7 fortsätter US-1 och US-2 i parsern.
- Öppen fråga till US-7: ska ett svar utan finish_reason visas som vanligt eller ge ett fel? Vi föreslår att texten visas, eftersom finish_reason bara säger varför svaret slutade.
