# Insikter och reflektioner — Hotellsystemet

## High Cohesion, Low Coupling & Separation of Concerns (`MySql.Data` i `Infrastructure`)

När `MySql.Data`-paketet installerades enbart i `Hotellsystemet.Infrastructure` blev det konkret varför Clean Architecture delar upp lösningen i separata projekt med riktade referenser.

- Varje projekt känner bara till det som krävs för sitt eget ansvar (**Separation of Concerns** / **High Cohesion**).
- Projekten slipper bero på delar de inte ska känna till (**Low Coupling** / **Dependency Inversion** i SOLID).
- Eftersom databasuppkopplingen och SQL-anropen bara hör hemma i `Infrastructure` är det logiskt att både `MySql.Data`-paketet och databaskopplingen bara finns där — medan `Domain`, `Application` och `UI` hålls helt oberoende av databastekniken.
