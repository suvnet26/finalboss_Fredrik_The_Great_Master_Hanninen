# Affärsregler — Hotellsystemet

Reglerna är uppdelade efter vilken domänmodell de hör till (utifrån [hotellsystemet_diagram.png](hotellsystemet_diagram.png)).
Regler märkta **[Domain]** kan valideras direkt i entiteten; regler märkta **[Service / SQL]** kräver kontroll mot befintliga poster i databasen/repositoryt.

---

## Domain Invariants (Domänregler)

### `RoomType`

- [x ] **[Domain]** `Name` får inte vara tom (`!string.IsNullOrWhiteSpace(Name)`).
- [ x ] **[Domain]** `Price` måste vara större än 0 (`Price > 0`).
- [ ] **[Domain]** `Capacity` måste vara minst 1 (`Capacity >= 1`).

---

### `Room`

- [x ] **[Domain]** `RoomNr` får inte vara tom (`!string.IsNullOrWhiteSpace(RoomNr)`).
- [x ] **[Domain]** `ActiveFrom` måste vara ett giltigt datum (`ActiveFrom != default`); `ActiveTo` är valfritt (`DateOnly?`, där `null` betyder öppet tillsvidare).
- [x ] **[Domain]** Om `ActiveTo` har värde måste `ActiveTo >= ActiveFrom`.
- [x ] **[Domain]** Rummet är bokningsbart för en period `[fromDate, toDate]` endast om:
  ```csharp
  fromDate >= ActiveFrom
    && (!ActiveTo.HasValue || toDate <= ActiveTo.Value)
  ```
- [ x] **[Service / SQL]** **Sätta `ActiveTo` (stänga rum):** Endast tillåtet om det inte finns någon aktiv `RoomToBooking` för detta `RoomId` med `ToDate > newActiveTo` (dvs. ingen bokning som pågår efter kl. 12:00 det datumet och framåt).
- [x ] **[Service / SQL]** **Ändra rum (t.ex. byta `RoomTypeId`):** Befintlig `Room`-post ändras inte direkt. Den nuvarande versionen måste först ha ett `ActiveTo`, och en ny `Room`-post skapas med nytt `Id` och samma `RoomNr` så att historik, gamla priser och rumstyp bevaras.
- [ ] **[Service / SQL]** **Inga överlappande rumsnummer:** Två `Room`-poster med samma `RoomNr` får aldrig ha överlappande `[ActiveFrom, ActiveTo]`-perioder (hotellet får aldrig sälja två olika rum med samma `RoomNr` samtidigt).

---

### `RoomToBooking`

- [x ] **[Domain]** `PriceAtBooking` måste vara `>= 0` och sparas som ögonblicksbild per natt vid bokningstillfället (så framtida prisändringar på `RoomType` inte påverkar befintliga bokningar).
- [x ] **[Domain]** Minst en natt: `ToDate > FromDate`.
- [x ] **[Domain]** Vistelsetider: incheckning från `FromDate` kl. **15:00**, utcheckning senast `ToDate` kl. **12:00**.
- [ x] **[Domain]** **Incheckning (`CheckInDate`):** Kan bara sättas om `CheckInDate == null` (en redan incheckad vistelse kan inte checkas in igen). Sätts till `DateTime.Now`.
- [x] **[Domain]** **Utcheckning (`CheckoutDate`):** Kan bara sättas om `CheckInDate != null && CheckoutDate == null` (måste ha en aktiv incheckning först) och `CheckoutDate > CheckInDate`. Sätts till `DateTime.Now`.
- [ x] **[Service / SQL]** **Ingen dubbelbokning:** Två aktiva `RoomToBooking` för samma `RoomId` får inte överlappa:
  ```csharp
  // Krock (otillåtet):
  existing.FromDate < newToDate && existing.ToDate > newFromDate
  ```
  _(Notera: `existing.ToDate == newFromDate` är **tillåtet** eftersom föregående gäst checkar ut kl. 12:00 och nästa checkar in kl. 15:00.)_

---

### `Booking`

- [x ] **[Domain]** `Email` får inte vara tom och måste ha giltigt e-postformat.
- [x ] **[Domain]** `TotalPrice` är ett härlett värde (sparas inte i databasen) och räknas ut från bokningens `RoomToBooking`-rader (`Nights * PriceAtBooking`) samt eventuella tillägg.
- [ ] **[Domain]** En bokning måste innehålla minst en kopplad `RoomToBooking`.
- [ ] **[Domain]** `Status` har värdena `Confirmed`, `Completed` eller `Cancelled` (börjar som `Confirmed`).
- [ ] **[Domain]** `IsPaid` stödjer förskottsbetalning; betalning valideras vid utcheckning och `Status` kan endast sättas till `Completed` när `IsPaid == true` (och utcheckning är genomförd).

---

### `Review`

- [ ] **[Domain]** `Grade` måste ligga inom giltigt betygsintervall (t.ex. `1 <= Grade && Grade <= 5`).
- [ ] **[Domain]** `Description` är valfri (`null` tillåtet).
- [ ] **[Domain]** `CreatedAt` sätts automatiskt när recensionen skapas (`DateTime.Now` / `DateTime.UtcNow`).
- [ ] **[Service / SQL]** Max **1** recension per bokning (`BookingId` är PK) och recension kan bara lämnas för en avslutad bokning (`Booking.Status == Completed`).

---

## Övriga applikations- och UI-regler

### Applikationsflöde

- [ ] **[Service]** Tillfälliga reservationer under pågående bokningsflöde hålls i minnet och sparas inte i databasen förrän bokningen slutförs.

### Input-validering (UI)

- [ ] **[UI]** `ReadIntRange(int min, int max)` måste alltid returnera en giltig `int` inom intervallet `min <= value && value <= max`. Om användaren skriver något som inte är ett heltal (eller ligger utanför intervallet) ska ett tydligt felmeddelande visas och användaren får försöka igen.
- [ ] **[UI]** `ReadDate(string prompt)` måste alltid returnera en giltig `DateOnly` i exakt format `yyyy-MM-dd` (`CultureInfo.InvariantCulture`, `DateTimeStyles.None`). Om användaren skriver ett ogiltigt datum eller fel format ska ett tydligt felmeddelande visas och användaren får försöka igen.
