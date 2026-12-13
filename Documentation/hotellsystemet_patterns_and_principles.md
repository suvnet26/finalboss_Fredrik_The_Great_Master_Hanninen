# Designmönster och principer — Hotellsystemet

## Felhantering (`try` / `catch`) i 4-lagersarkitektur

Minnesregel: **`throw` bubblar alltid uppåt genom anropskedjan tills det träffar en `catch`** — fånga därför bara ett fel där du faktiskt kan göra något vettigt åt det.

- **`Domain` / `Application`:** Nästan aldrig `try/catch` — kasta (`throw new ...`) bara tydliga fel när en affärsregel bryts.
- **`Infrastructure`:** Använd bara `try/catch` när något måste städas upp (t.ex. `tran.Rollback();`), och kasta sedan alltid vidare felet med `throw;` så det fortsätter bubbla uppåt.
- **`UI`:** Enda stället där felet fångas och stoppas — visa ett begripligt felmeddelande till användaren istället för att programmet kraschar.
- Undvik tomma `catch { }` och använd `TryParse` istället för `try/catch` vid vanlig inputvalidering.
