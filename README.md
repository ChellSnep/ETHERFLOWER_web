# EtherFlower

Wizytówka, sklep i darmowa biblioteka PDF dla systemu TableTop RPG EtherFlower.

- **Frontend:** SvelteKit, TypeScript
- **Backend:** C# / ASP.NET Core Web API (.NET 10), Entity Framework Core
- **Baza danych:** PostgreSQL

## Uruchomienie

Wymagany jest [Docker Desktop](https://www.docker.com/products/docker-desktop/).

```bash
docker compose up --build
```

| Adres                            | Co to jest                    |
| -------------------------------- | ----------------------------- |
| http://localhost:5173            | strona (frontend)             |
| http://localhost:5080/scalar     | dokumentacja i testowanie API |
| http://localhost:5080/api/status | stan bazy i liczba rekordów  |

Baza i dane przykładowe tworzą się same przy pierwszym starcie API.

```bash
docker compose down        # zatrzymanie (dane w bazie zostają)
docker compose down -v     # zatrzymanie i skasowanie bazy (seed wstawi dane od nowa)
```

Własne hasło do bazy można ustawić w pliku `.env` obok `docker-compose.yml`: `DB_PASSWORD=...`.

## Struktura

```
backend/
  EtherFlower.Api/             kontrolery, DTO, Program.cs
  EtherFlower.Core/            encje
  EtherFlower.Infrastructure/  DbContext, konfiguracje, migracje, seed
frontend/                      SvelteKit
storage/pdf/                   pliki PDF biblioteki (w bazie są tylko metadane)
```

## Migracje bazy

Wymagane: .NET 10 SDK i narzędzie `dotnet-ef` w wersji zgodnej z EF Core (`dotnet tool install --global dotnet-ef --version 10.0.X`).

Baza musi działać (`docker compose up -d db`). Polecenie `dotnet ef` łączy się z nią przez port 5433:

```bash
# Git Bash
export ConnectionStrings__Default="Host=localhost;Port=5433;Database=etherflower;Username=ether;Password=ether_dev"

# PowerShell
$env:ConnectionStrings__Default = "Host=localhost;Port=5433;Database=etherflower;Username=ether;Password=ether_dev"

dotnet ef migrations add NazwaMigracji --project backend/EtherFlower.Infrastructure --startup-project backend/EtherFlower.Api --output-dir Data/Migrations
```

Migracje stosują się same przy starcie API.

## Konta i logowanie

Użytkownicy rejestrują się na `/rejestracja` i logują na `/logowanie`. Hasła są w bazie tylko jako hash (ASP.NET Core Identity), a po zalogowaniu API wydaje token JWT, który serwer SvelteKit trzyma w ciasteczku `httpOnly`.

Przy pierwszym starcie API tworzy role `Admin` i `Customer` oraz konto administratora. Domyślne dane są w `docker-compose.yml` (`admin@etherflower.local` / `Admin12345`) i służą tylko do pracy lokalnej. Własne wartości ustaw w pliku `.env` obok `docker-compose.yml`:

```
ADMIN_EMAIL=twoj@adres.pl
ADMIN_PASSWORD=TwojeHaslo123
JWT_KEY=dlugi-losowy-ciag-min-32-znaki
```

Uruchamiając API poza Dockerem (`dotnet run`), ustaw zmienną `Jwt__Key` (min. 32 znaki) oraz opcjonalnie `Admin__Email` i `Admin__Password`.
