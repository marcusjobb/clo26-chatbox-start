# Backlog

Marcus är Product Owner. Ni skriver user stories, estimerar och tar dem i prioritetsordning. En story i taget.

## Så skriver ni en story

```
### US-1: Tomten svarar på min fråga
Som användare vill jag skriva en fråga och få ett svar, så att jag kan prata med tomten.
Estimat: 3 timmar     Status: Klar     Sprint: 1     Ansvarig: <namn>

Acceptanskriterier (Gherkin):
  Scenario: Ett vanligt svar
    Given en chatt med en leverantör som svarar "Ho ho ho!"
    When jag frågar "Hej tomten"
    Then får jag svaret "Ho ho ho!"

  Scenario: Leverantören svarar med fel
    Given en leverantör som svarar 401
    When jag frågar "Hej"
    Then får jag ett felmeddelande och appen kraschar inte
```

Tips: en story per slice är en bra start. Skriv scenarierna innan ni skriver testerna, och låt varje scenario bli minst ett test.

## Stories


| ID | Story | Acceptanskriterier | Estimat | Status | Sprint | Ansvarig |
|----|-------|---------|--------|--------|--------|----------|
| US-1 | Som användare vill jag kunna skriva en fråga och få ett svar, så att jag kan prata med Tomten. | Scenario: Ett vanligt svar. **Given** en chatt med en leverantör som svarar "Ho ho ho!" **When** jag frågar "Hej tomten" **Then** får jag svaret "Ho ho ho!" | 3 | Att göra | 1 | Ansvarig |
| US-2 | Som användare vill jag få begripliga felmeddelanden när något går fel, så att jag förstår vad som har hänt utan att applikationen kraschar. | Scenario 1: Fel från API. **Given** att API:t returnerar ett fel, oavsett statuskod. **When** svaret tolkas **Then** får användaren ett begripligt felmeddelande utan att applikationen kraschar. Scenario 2: Avbrutet svar. **Given** att API:t returnerar ett avbrutet svar. **When** svaret tolkas **Then** informeras användaren om att svaret har avbrutits. Scenario 3: Ogiltigt eller tomt svar. **Given** att API:t returnerar ogiltig JSON eller ett tomt svar. **When** svaret tolkas **Then** får användaren ett begripligt felmeddelande utan att applikationen kraschar. | 8 | Att göra | 1 | Ansvarig |
| US-3 | Som användare vill jag att Tomten minns tidigare meddelanden i vårt samtal, så att jag kan ställa följdfrågor utan att behöva upprepa mig. | Scenario 1: Spara samtalshistorik. **Given** att ett samtal har startats. **When** användaren skickar ett meddelande och får ett svar **Then** sparas både meddelandet och svaret i samtalshistoriken. Scenario 2: Använda samtalshistorik. **Given** att det finns tidigare meddelanden och svar. **When** användaren skickar ett nytt meddelande **Then** skickas hela samtalshistoriken tillsammans med det nya meddelandet till chattklienten i rätt ordning. |5| Att göra | 1 | Ansvarig |
| US-4 | Som användare vill jag att Tomten känner till fakta om sin verkstad, så att jag kan ställa frågor om verkstaden utan att själv behöva ge honom informationen. | Scenario: Fördefinierade fakta. **Given** att ett samtal har startats med fördefinierade fakta om tomteverkstaden. **When** användaren skickar ett meddelande **Then** skickas dessa fakta med till chattklienten vid varje anrop. | 5 | Att göra | 2 | Ansvarig |
| US-5 | Som användare vill jag att Tomten har en vänlig och julig personlighet, så att det känns som att jag pratar med Tomten. | Scenario: Tomtens personlighet. **Given** att ett samtal har startats med en systemprompt som beskriver Tomtens personlighet. **When** användaren skickar ett meddelande **Then** skickas systemprompten med till chattklienten vid varje anrop. | 5 | Att göra | 2 | Ansvarig |
| US-6 | Som användare vill jag kunna starta ett nytt samtal, så att tidigare meddelanden inte påverkar det nya samtalet. | Scenario: Nytt samtal. **Given** att det finns en tidigare samtalshistorik. **When** användaren startar ett nytt samtal **Then** rensas tidigare frågor och svar medan systemprompten och de fördefinierade fakta finns kvar. | 8 | Att göra | 2 | Ansvarig |
| US-7 | Som användare vill jag kunna spara och ladda ett samtal, så att jag kan fortsätta prata med Tomten vid ett senare tillfälle. | Scenario 1: Spara samtal. **Given** att ett samtal pågår. **When** användaren väljer att spara samtalet **Then** sparas samtalshistoriken. Scenario 2: Ladda samtal. **Given** att ett sparat samtal finns. **When** användaren väljer att ladda samtalet **Then** återställs samtalshistoriken. Scenario 3: Radera samtal. **Given** att ett sparat samtal finns. **When** användaren väljer att radera samtalet **Then** tas den sparade informationen bort. |13 | Att göra | 2 | Ansvarig |
| US-8 | Som användare vill jag kunna ha långa samtal med Tomten utan att samtalshistoriken växer obegränsat, så att chatten fungerar effektivt. | Scenario: Begränsad historik. **Given** att samtalshistoriken överskrider den bestämda gränsen. **When** användaren skickar ett nytt meddelande **Then** skickas endast den tillåtna mängden samtalshistorik med och systemprompten ligger fortfarande först. |13 | Att göra | 2 | Ansvarig |



(Status: Att göra, Pågår, Klar.)

## Sprintar

| Sprint | Datum | Vad blev klart | Vad lärde vi oss | Estimerat mot faktiskt |
|--------|-------|----------------|------------------|------------------------|
| 1 | 14-18 dec | | | |
| 2 | 21 dec-3 jan | | | |

## Beslut och öppna frågor

-
