# Hotellsystemet

Konsolbaserat hotellbokningssystem byggt i **C# (.NET 10)** med **Clean Architecture** (4 lager) och **TDD**.

## Tech Stack

- **Språk & plattform:** C# / .NET 10
- **Databas:** MySQL / MariaDB (`MySql.Data`, `Dapper`, `DotNetEnv`)
- **Testning:** xUnit (TDD med Domain-tester och Service-tester via Test Doubles)

## Mappstruktur

```text
Hotellsystemet/
├── src/
│   ├── Hotellsystemet.Domain/         # Entiteter & domänregler (inga beroenden)
│   ├── Hotellsystemet.Application/    # Services, DTOs & repository-interfaces
│   ├── Hotellsystemet.Infrastructure/ # MySQL/Dapper-repositories, SQL-schema & seeder
│   └── Hotellsystemet.UI/             # Konsolmenyer, input-hjälpare & Program.cs (Composition Root)
├── tests/
│   └── Hotellsystemet.Tests/          # Enhetstester (Domain, Application) & Stubs
└── Documentation/                     # ER-diagram, flödesdiagram, designbeslut & affärsregler
```

## Implementerade affärsregler

- **`RoomType`:** Namn får inte vara tomt; `Price > 0`.
- **`Room`:** `RoomNr` får inte vara tomt; giltigt `ActiveFrom`; `ActiveTo >= ActiveFrom`; endast bokningsbart inom sin aktiva period; `ActiveTo` får bara sättas utan bokningar efter kl. 12:00 det datumet; ändring av rum kräver `ActiveTo` på nuvarande version så historik bevaras.
- **`RoomToBooking`:** Minst 1 natt (`ToDate > FromDate`); `PriceAtBooking >= 0` sparas som ögonblicksbild per natt så framtida prisändringar på `RoomType` inte påverkar befintliga bokningar; incheckning från kl. 15:00 och utcheckning senast kl. 12:00; incheckning kräver `CheckInDate == null`; utcheckning kräver aktiv incheckning och `CheckoutDate > CheckInDate`; ingen dubbelbokning (byte samma dag tillåts).
- **`Booking`:** Giltigt e-postformat; `TotalPrice` är härlett och räknas ut från bokningens `RoomToBooking`-rader.

## Kom igång

1. **Skapa `.env` i rotmappen** genom att kopiera `.env.example` och fylla i dina MySQL-uppgifter:

   ```powershell
   copy .env.example .env
   ```

   ```env
   CONNECTION_STRING="Host=your_host;Port=your_port;User=your_username;Database=your_database;Password=your_password;"
   ```

2. **Starta applikationen** _(skapar tabeller och seedar testdata automatiskt vid start)_:

   ```powershell
   dotnet run --project src/Hotellsystemet.UI
   ```

3. **Kör enhetstesterna:**
   ```powershell
   dotnet test
   ```
