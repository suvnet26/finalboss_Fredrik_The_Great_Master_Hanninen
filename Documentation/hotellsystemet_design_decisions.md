# Designbeslut Hotellsystemet

- Incheckning från 15:00
- Utcheckning senast 12:00
- 23-24 blir 23 klockan 15 till 24 klockan 12

* Datumintervall (FromDate/ToDate) istället för natt-per-rad: Spara 1 rad per vistelse för att slippa 365 rader per rum och år.
* Validering i SQL (Turing-komplett): Lösa krockkontrollen algoritmiskt i SQL (t.ex. Via en procedure) istället för att tvinga fram databasregler via BookedNight.
* Tillfälliga reservationer under pågående bokning hålls utanför databasen (i minnet/servern), eftersom det inte finns någon poäng med att spara transient data på disk.
* `ActiveFrom` och `ActiveTo` istället för `Status` / `IsActive` i `Room`: Visar exakt under vilken period rummet är i drift (t.ex. vid planerad renovering eller ombyggnad) utan att radera historik.

* Man kan bara ändra ett rum som har ett slutdatum activeTo och man kan bara sätta ett slutdatum för ett rum som inte har bokningar under det datumet efter klockan 12 och efter.
  - Säg att vi ska göra om rummet från ett dubbelrum till ett singelrum. Då kan vi inte ha bokningar i framtiden där det står att rummet är ett dubbelrum med kapacitet två.
  * rummet kommer få nytt id så historik och gamla priser och rumstyp bevaras.
* För att sätta ett slutdatum (`ActiveTo`) på ett rum: Det får inte finnas några bokningar efter kl. 12 det datumet och framåt.
* Det får aldrig finnas två rum med samma `RoomNumber` vars aktiva perioder (`ActiveFrom`–`ActiveTo`) överlappar varandra (så hotellet inte säljer två olika rum 101 samtidigt).
* `IsPaid` på `Booking` behålls för att stödja förskottsbetalning; vid utcheckning valideras att betalning är gjord innan bokningen kan slutföras.
* `Booking.Status` har värdena `Confirmed`, `Completed` och `Cancelled` (in- och utcheckning spåras via `CheckInDate`/`CheckoutDate` på `RoomToBooking` för att undvika dubbellagring).
* `TotalPrice` på `Booking` tas bort som lagrad kolumn och blir istället ett härlett attribut (3NF): priset per natt sparas som ögonblicksbild i `RoomToBooking.PriceAtBooking` (på samma sätt som `AddOnToRoomToBooking.PriceAtBooking`), vilket både förhindrar inkonsistent data och gör det möjligt att skriva ut specificerade kvitton per rum/tillägg.

## Avgränsningar

- **Inputvalidering:** Alla inputfält (t.ex. `phoneNumber`) valideras inte fullt ut på grund av tidsbegränsning. Fokus ligger på att implementera och testa centrala valideringar (t.ex. menyval, datum och domänregler) för att visa principen och arkitekturen.

## AI-användning

- **Dokumentation och struktur:** AI har främst använts som skriv- och struktureringsstöd för dokumentation — t.ex. genom att ge explicita instruktioner som _"lägg in designbeslut om avgränsningar för validering..."_, _"lägg in designbeslut för..."_ eller _"lägg in affärsregel i dokumentation för..."_. Alla beslut, regler och allt innehåll är helt och hållet mina egna, inte förslag genererade av AI.
- **Designmönster och kodstil:** Arkitektur, designmönster och kodstil bygger till största del på egna anteckningar från lektionerna samt kodexempel från SUVNET och SUVNET Klassrum.
- **Felsökning och regex:** I vissa fall har AI använts som bollplank för att snabbare hitta syntaxfel och kompilatorfel när jag kört fast, samt för att generera regexar (t.ex. för e-postvalidering).
