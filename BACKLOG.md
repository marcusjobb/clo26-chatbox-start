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

| ID | Story | Estimat | Status | Sprint | Ansvarig |
|----|-------|---------|--------|--------|----------|
| US-1 | | | | | |
| US-2 | Felmeddelanden vid fel trots 200 och fel mitt i svaret | 4 h | Klar | 1 | Martin |
| US-3 | | | | | |
| US-4 | | | | | |
| US-5 | | | | | |

(Status: Att göra, Pågår, Klar.)

```
### US-2: Felmeddelanden vid fel trots 200 och fel mitt i svaret
Som användare vill jag få besked när svaret är trasigt, så att jag inte tror att en halv text är ett svar.
Estimat: 4 timmar     Status: Klar     Sprint: 1     Ansvarig: Martin

Acceptanskriterier:
  Scenario: Fel trots 200
    Given ett svar med statuskod 200 och ett fel
    When jag frågar tomten
    Then får jag ett felmeddelande

  Scenario: Svaret avbryts mitt i
    Given ett svar som slutar mitt i
    When jag frågar tomten
    Then får jag ett felmeddelande i stället för halva texten

  Scenario: Svaret är inte JSON
    Given ett svar som är en HTML-sida
    When jag frågar tomten
    Then får jag ett felmeddelande

  Scenario: Tomt svar
    Given ett svar utan text
    When jag frågar tomten
    Then får jag ett felmeddelande
```
## Sprintar

| Sprint | Datum | Vad blev klart | Vad lärde vi oss | Estimerat mot faktiskt |
|--------|-------|----------------|------------------|------------------------|
| 1 | 14-18 dec | | | |
| 2 | 21 dec-3 jan | | | |

## Beslut och öppna frågor

-
