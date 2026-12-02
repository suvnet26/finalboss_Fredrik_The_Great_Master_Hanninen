# Designbeslut Hotellsystemet

- Incheckning från 15:00
- Utcheckning senast 12:00
- 23-24 blir 23 klockan 15 till 24 klockan 12

* Datumintervall (FromDate/ToDate) istället för natt-per-rad: Spara 1 rad per vistelse för att slippa 365 rader per rum och år.
* Validering i SQL (Turing-komplett): Lösa krockkontrollen algoritmiskt i SQL (t.ex. Via en procedure) istället för att tvinga fram databasregler via BookedNight.
* Tillfälliga reservationer under pågående bokning hålls utanför databasen (i minnet/servern), eftersom det inte finns någon poäng med att spara transient data på disk.
* IsActive istället för Status i Room: Tydlig flagga för om rummet är i drift (t.ex. Stängt för renovering) utan att radera historik.

* Man kan bara ändra ett rum som är isActive false och man kan bara sätta ett rum till isActive false som inte har framtida bokningar.
  - Säg att vi ska göra om rummet från ett dubbelrum till ett singelrum. Då kan vi inte ha bokningar i framtiden där det står att rummet är ett dubbelrum med kapacitet två.
* För att sätta ett rum till IsActive = false: Det får inte finnas några framtida bokningar.
* Det får bara finnas ETT ENDA rum med samma RoomNumber som är IsActive = true samtidigt (så hotellet inte säljer två olika rum 101 samtidigt).
