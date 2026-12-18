# Gruppen

## Grupp

- **Gruppnamn:** Grupp 4
- **Leverantör ni främst använder:** OpenRouter
- **Kanban-verktyg och länk:** GitHub Projects, https://github.com/users/raman-tajerian/projects/5/views/1
- **Inbjudan till `marcusjobb` bekräftad:** [X] ja

## Medlemmar och Scrum-roller

| Namn | Roll i gruppen | Ansvar i koden (klasser, tester, dokument) |
|------|----------------|--------------------------------------------|
| Raman | Scrum Master (sprint 1) | Kanbantavlan, `GRUPP.md`, `SCRUM.md`, `BACKLOG.md` |
| David | Testansvarig (sprint 1) | US-1: `OpenRouterResponseParser`, felformer 401, 402, 429 och 400 |
| Martin | Git-ansvarig (sprint 1) | US-2: `OpenRouterResponseParser`, fel trots 200 och fel mitt i svaret |
| Anton | Dokumentationsansvarig (sprint 1) | US-3: `ChatSession`, historiken. Håller `README.md` och `RAPPORT.md` aktuella |

## Roller i Scrum

| Namn | Roll sprint 1 | Roll sprint 2 |
|------|---------------|---------------|
| Raman | Scrum Master | Dokumentationsansvarig |
| David | Testansvarig | Scrum Master |
| Martin | Git-ansvarig | Testansvarig |
| Anton | Dokumentationsansvarig | Git-ansvarig |

Samma som i `SCRUM.md`. Ingen har samma roll i båda sprintarna.

## Vem gjorde vad

Skriv in varje persons git-namn exakt som det står i `git config user.name`. Skriv ingen e-postadress. Läraren använder tabellen mot git-historiken.

| Namn | Git-namn (`user.name`) | Ansvar i koden | Ansvar i dokument |
|------|------------------------|----------------|-------------------|
| Raman | Raman Tajerian | Hjälper till vid behov, granskar PR:er | `GRUPP.md`, `SCRUM.md`, `BACKLOG.md`, kanbantavlan |
| David | David Billfeldt | US-1, slice 1 (felformer före svar) | Gherkin för US-1 i `BACKLOG.md` |
| Martin | Martin | US-2, slice 1 (fel trots 200, fel mitt i, egna fall) | Gherkin för US-2, beslutet om halv text i `RAPPORT.md` |
| Anton | Abjorq | US-3, slice 3 (historik i `ChatSession`) | Gherkin för US-3, `README.md` |

## Gruppregler

Skriv minst fem regler som ni faktiskt kommer att följa.

1. Hur ofta ni syncar: Daily scrum varje vardag (tid och sätt står i `SCRUM.md`). Alla kör `git pull` på `main` innan de börjar ett nytt kort.
2. Hur ni gör branch och merge (feature-branch per uppgift, PR granskad av en annan, mergad inom ett dygn, ingen push på `main`): En feature-branch per uppgift, till exempel `feature/us-1-felmeddelanden`. En PR som en annan person granskar och godkänner. Mergad inom ett dygn, och branchen raderas efter merge. Bara vanlig merge, ingen squash eller force-push. Ingen pushar på `main`.
3. Hur ni fördelar uppgifter (en slice i taget): Ett kort per person i taget, och högst ett kort i `Pågår` per person. Var och en tar sitt kort och sätter sitt namn på det. Kortet flyttas direkt när något händer.
4. Hur ni hanterar oenighet: Vi tar upp det på daily eller i en tråd. Kommer vi inte överens röstar vi, och Scrum Master har utslagsröst. Kvarstående frågor går till Marcus som Product Owner.
5. Hur ni använder AI tillsammans, och hur ni granskar det: AI är ett stöd och ingen ersättning. Vi skriver testerna och koden själva, och den som tar emot ett förslag måste kunna förklara det. All AI-användning redovisas i AI-deklarationen i `RAPPORT.md`. Vi kör `CODEREVIEW_PROMPT.md` före inlämning.
6. Tester först: Varje slice börjar med ett rött test, sedan gör vi det grönt. `dotnet test` ska vara grönt innan en PR öppnas.
7. Hemligheter: API-nycklar läggs aldrig i repot. Vi använder user-secrets eller en miljövariabel.
8. Identitet: Alla committar med sin egen identitet och GitHubs noreply-adress, så att ingen privat e-post hamnar i den publika historiken.

## Kanban-status vid inlämning

- Antal kort i Done: [fylls i vid inlämning]
- Antal kort kvar i Backlog: [fylls i vid inlämning]
