# Scrum: roller, daily scrum och sprintar

## Sprintarna

| Sprint | Datum | Sprintreview |
|--------|-------|--------------|
| 1 | mån 14 dec till fre 18 dec | Fre 18 dec 09-11, handledning online |
| 2 | mån 21 dec till sön 3 jan (tenta ons 23 dec, jul däremellan) | Mån 4 jan, som en del av presentationen, tillsammans med retrospektiven |

## Kanban-tavlan och Scrum

Sprintens stories ligger på er kanbantavla (länk i `GRUPP.md`), i kolumnerna `Backlog`, `Sprint`, `Pågår`, `Granskning` och `Klart`. Daily scrum utgår från tavlan:
vad flyttades, vad fastnar, och vilken PR väntar på en granskare?

## Roller (rapporteras här, och i `GRUPP.md`)

Varje person har **en roll per sprint**, och ingen har samma roll i båda sprintarna. Marcus är Product Owner.

| Roll | Vad rollen gör |
|------|----------------|
| **Scrum Master** | Ser till att mötena sker och att ni följer arbetssättet. Tar bort hinder. Håller daily scrum. Skriver sprintens rader här. |
| **Testansvarig** | Ser till att varje slice har tester först, och att `dotnet test` är grönt på `main`. |
| **Git-ansvarig** | Ser till att feature-brancher, PR:er och merge följer reglerna (se `START_HAR.md`). Städar gamla brancher. |
| **Dokumentationsansvarig** | Ser till att `README.md`, `RAPPORT.md` och `BACKLOG.md` hålls aktuella. |

Alla utvecklar kod oavsett roll, och alla committar.

| Namn | Roll sprint 1 | Roll sprint 2 |
|------|---------------|---------------|
| Raman | Scrum Master | Dokumentationsansvarig |
| David | Testansvarig | Scrum Master |
| Martin | Git-ansvarig | Testansvarig |
| Anton | Dokumentationsansvarig | Git-ansvarig |

## Daily scrum: planeringen

- **Tid:** samma tid varje dag kl 9
- **Hur:** Discord
- **Längd:** högst 15 minuter
- **Tre frågor, var och en:** Vad gjorde jag sedan sist? Vad gör jag idag? Vad hindrar mig?
- **Under jul (24 dec till 3 jan):** En skriftlig daily i en tråd varannan dag, och ett möte efter nyår

## Daily scrum: loggen

En rad per möte, kort. Hindren är det viktigaste. Fyll i varje gång, inte i efterhand.

| Datum | Vilka var med | Hinder | Beslut |
|-------|---------------|--------|--------|
| 2026-12-15 | Alla | Förstå uppgiften och komma igång med startrepot. | Vi läser igenom uppgiften och koden för att börja. |
| 2026-12-16 | Alla | Rollfördelning i gruppen. | Vi sätter upp kanbantavlan och fördelar roller och uppgifter. |
| 2026-12-17 | Alla | Att komma igång med varsin del utan krockar. | Vi påbörjar US-1, US-2 och US-3 och städar upp inför review på fredag. |
| 2026-12-18 | Alla | Avstämning inför Sprint 1-review och genomgång av kvarvarande PR/dokumentstatus. | Vi genomförde Sprint 1-review med Marcus och stängde Sprint 1 med alla planerade stories i hamn. |
| 2026-12-19 | Alla | Uppföljning efter reviewen och att hålla koll på gemensamma filer. | Vi fortsätter med upprensning efter merge och synkar lokal `main` innan nästa steg. |
| 2026-12-21 | Alla | Otydliga kortnamn på tavlan och risk för krasch i `OpenRouterResponseParser` om `choices` saknas. | Vi byter till Sprint 2-roller där uppgifterna roterar, döper om korten till US/TASK/TEST/DOC och lägger in Sprint 2-storyerna i `BACKLOG.md`. |
| 2026-12-22 | Alla | Avvägning mellan nya Sprint 2-kort (`US-4`, `US-5`, `US-6`, `TASK-1`, `TASK-2`) | Vi prioriterar G kraven först och låter VG-kort ligga i Backlog tills vi vet vad vi hinner. |
| 2026-12-23 | Alla | Tentadag, inget riktigt möte i gruppen | Kort avstämning i chatten; inga tyngre uppgifter eller nya saker under dagen. |

## Sprintplanering

**Sprint 1** (mån 14 dec)
- Mål: `OpenRouterResponseParser` tål alla felformer, och `ChatSession` minns samtalet (slice 1 och 3).
- Stories vi tar (se `BACKLOG.md`): US-1 (David), US-2 (Martin) och US-3 (Anton), samt DOC-1 (Raman: kanban och dokument).
- Estimat totalt: 12 timmar för US-1 till US-3.
- Ändring under sprinten: våra första US-2 och US-3 handlade om `OneMinAiResponseParser` och `OllamaResponseParser`. När vi läste uppgiften och koden noggrannare såg vi att de redan var färdiga och hade egna tester. Vi ändrade därför korten till slice 1 (fel trots 200 och fel mitt i svaret) och slice 3 (historiken) innan arbetet på dem hade börjat.

**Sprint 2** (mån 21 dec)
- Mål: tomten kan fakta från start, pratar elfiskt och kan starta ett nytt samtal (slice 4, 5 och 6).
- Stories vi tar: US-4, US-5 och US-6.
- Estimat totalt: 7 timmar, plus `RAPPORT.md`, `README.md`, städning och kodgranskning.

## Sprintreview och retrospektiv

| Sprint | Vad blev klart (visade vi Marcus) | Vad blev inte klart, och varför | Vad gjorde vi bra | Vad ändrar vi till nästa sprint |
|--------|-----------------------------------|---------------------------------|-------------------|---------------------------------|
| 1 | US-1, US-2 och US-3 blev klara och mergade till `main`, och vi visade dem för Marcus på reviewen fre 18 dec. Han tyckte att allt såg väldigt bra ut, att vi hade ett bra samarbete, att vi kommit långt och att testerna såg bra ut. Kanbantavlan, skyddad `main` och dokumenten (GRUPP, SCRUM och BACKLOG) kom också på plats. | Inget av det vi planerade för sprint 1 blev över. Vi hann med alla delar, och tiden stämde med det vi beräknade. | Alla fick en egen story och en egen branch. `main` skyddades så att allt går via PR med granskning. Vi bytte våra första US-2 och US-3 tidigt, eftersom de handlade om kod som redan var färdig. Samarbetet fungerade bra. | Vi skriver `BACKLOG.md` på ett ställe i taget, så att vi inte får två versioner. Vi mergar en PR i taget i `ChatSession` och hämtar senaste `main` före varje ny branch. Vi kör kodgranskningen 30-31 dec och inte kvällen före inlämning. |
| 2 | [fylls i mån 4 jan] | [fylls i mån 4 jan] | [fylls i mån 4 jan] | [fylls i mån 4 jan] |
