# EtherFlower

Strona internetowa systemu TableTop RPG **EtherFlower**: wizytówka (świat, zasady, klasy), sklep z podręcznikiem i dodatkami oraz darmowa biblioteka PDF do przeglądania online i pobrania. Projekt na zajęcia „Integrowanie aplikacji .NET z systemami baz danych”.

| Warstwa          | Technologia                                                |
| ---------------- | ---------------------------------------------------------- |
| Frontend         | SvelteKit, TypeScript, Tailwind CSS                        |
| Backend          | C# / ASP.NET Core Web API (.NET 10), Entity Framework Core |
| Baza danych      | PostgreSQL 17                                              |
| Uwierzytelnianie | ASP.NET Core Identity + tokeny JWT                         |
| Testy            | xUnit, Testcontainers (prawdziwy PostgreSQL w Dockerze)    |

## Szybki start

Wymagany jest tylko [Docker Desktop](https://www.docker.com/products/docker-desktop/).

```bash
docker compose up --build
```

| Adres                            | Co to jest                    |
| -------------------------------- | ----------------------------- |
| http://localhost:5173            | strona (frontend)             |
| http://localhost:5173/admin      | panel administracyjny         |
| http://localhost:5080/scalar     | interaktywna dokumentacja API |
| http://localhost:5080/api/status | stan bazy i liczba rekordów  |

Baza, migracje, dane przykładowe i konto administratora tworzą się same przy pierwszym starcie API. Domyślne konto administratora to `admin@etherflower.local` / `Admin12345` (tylko do pracy lokalnej, patrz [Konfiguracja](#konfiguracja)).

```bash
docker compose down        # zatrzymanie (dane w bazie zostają)
docker compose down -v     # zatrzymanie i skasowanie bazy (seed wstawi dane od nowa)
```

## Architektura

```mermaid
flowchart LR
    B[Przeglądarka] -->|HTML| W[SvelteKit<br/>serwer Node, SSR]
    W -->|JSON, Bearer JWT| A[ASP.NET Core<br/>Web API]
    A -->|EF Core, Npgsql| D[(PostgreSQL)]
    A -->|odczyt/zapis| F[storage/pdf<br/>pliki PDF]
```

Przeglądarka rozmawia wyłącznie z serwerem SvelteKit. To on pobiera dane z API (w funkcjach `load` i akcjach formularzy), więc adres API nie jest widoczny w przeglądarce, strony są renderowane po stronie serwera (dobre dla SEO), a pliki PDF przechodzą przez serwer SvelteKit. Token JWT leży w ciasteczku `httpOnly`, niedostępnym dla JavaScriptu.

### Struktura repozytorium

```
backend/
  EtherFlower.Core/            encje domenowe (bez zależności od bazy)
  EtherFlower.Infrastructure/  DbContext, konfiguracje Fluent API, migracje, seed, tożsamość
  EtherFlower.Api/             kontrolery, DTO, usługi (zamówienia, JWT), Program.cs
  EtherFlower.Tests/           testy integracyjne (xUnit + Testcontainers)
frontend/                      SvelteKit
storage/pdf/                   pliki PDF biblioteki (w bazie są tylko metadane)
docker-compose.yml             baza + API + frontend
```

Zależności projektów .NET idą w jedną stronę: `Api → Infrastructure → Core`.

## Najważniejsze rozwiązania

- **Transakcje.** Złożenie zamówienia (zamówienie, pozycje i zmniejszenie stanów magazynowych) to jedna transakcja (`OrderService`). Anulowanie zamówienia zwraca towar w tej samej transakcji.
- **Blokowanie optymistyczne.** Produkt ma token współbieżności mapowany na systemową kolumnę PostgreSQL `xmin`. Dwa jednoczesne zamówienia na ostatnią sztukę kończą się sukcesem jednego i błędem 409 drugiego, a nie ujemnym stanem. Formularz edycji produktu w panelu też wykrywa zmianę dokonaną w międzyczasie.
- **Integralność w bazie.** Ograniczenia `CHECK` (ceny, stany, ilości), indeksy unikalne (slugi), klucze obce z jawnym zachowaniem przy usuwaniu, indeksy pod konkretne zapytania.
- **Zapytania.** Katalog używa LINQ z projekcją do DTO, `AsNoTracking`, filtrowania, sortowania i stronicowania po stronie bazy, wyszukiwania `ILIKE` z escapowaniem znaków specjalnych. Raport najczęściej pobieranych materiałów jest napisany w czystym SQL.
- **Migracje i dane.** Schemat powstaje z migracji EF Core (code-first) i jest stosowany przy starcie API. Dane przykładowe wstawia seed uruchamiany po migracji.
- **Bezpieczeństwo.** Hasła jako hashe (Identity), blokada konta po 5 nieudanych logowaniach, role `Admin` i `Customer`, ceny w zamówieniu zawsze z bazy, pliki PDF walidowane (rozmiar, rozszerzenie, nagłówek `%PDF-`, nazwa nadawana przez serwer), zamówienie widzi tylko właściciel (token albo adres e-mail z zakupu).

## API

Pełna, interaktywna dokumentacja jest pod `/scalar` (dokument OpenAPI pod `/openapi/v1.json`).

| Dostęp       | Endpointy                                                                                                                                                                                                                                                                                                                  |
| ------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Publiczne     | `GET /api/lore`, `/api/lore/{slug}` · `GET /api/categories` · `GET /api/products` (filtry, sortowanie, stronicowanie), `/api/products/{slug}` · `GET /api/resources`, `/api/resources/{slug}`, `/api/resources/{slug}/file` · `POST /api/orders` · `POST /api/auth/register`, `/api/auth/login` |
| Zalogowany    | `GET /api/auth/me` · `GET /api/orders/mine` · `GET /api/orders/{id}` (własne zamówienie)                                                                                                                                                                                                                         |
| Administrator | `/api/admin/dashboard` · `/api/admin/products`, `/categories`, `/lore` (CRUD) · `/api/admin/resources` (CRUD, przesyłanie PDF) · `/api/admin/orders` (lista, szczegóły, `PUT {id}/status`) · `GET /api/reports/top-downloads`                                                                       |

## Testy

Testy integracyjne używają **prawdziwego PostgreSQL** uruchamianego w kontenerze (Testcontainers), a nie bazy w pamięci, bo sprawdzają m.in. ograniczenia `CHECK`, klucze obce i kolumnę `xmin`. Wymagają działającego Dockera.

```bash
dotnet test backend/EtherFlower.Tests/EtherFlower.Tests.csproj
```

Co jest sprawdzane:

- **Baza:** migracje tworzą wszystkie tabele i ograniczenia, model nie ma niezapisanych zmian (nie zapomniano o migracji), ograniczenia `CHECK`, indeksy unikalne i klucze obce odrzucają błędne dane, kaskady usuwają powiązane wiersze.
- **Zamówienia:** poprawne naliczanie sum z cen z bazy, brak sprzedaży powyżej stanu przy równoległych zamówieniach, spójność magazynu, wycofanie nieudanego zamówienia, zwrot towaru przy anulowaniu, dozwolone przejścia statusów.
- **API (cała aplikacja w pamięci, prawdziwy routing, EF Core i Identity):** katalog (stronicowanie, sortowanie, wyszukiwanie, walidacja parametrów), zamówienia (kody 201/400/409/422), rejestracja i logowanie, polityka haseł, blokada konta, dostęp według ról, CRUD panelu admina, konflikt współbieżności przy edycji, przesyłanie i pobieranie PDF (podgląd nie liczy się jako pobranie).

Frontend: `cd frontend && npm run check && npm run build`. Oba kroki, razem z testami backendu, uruchamia GitHub Actions (`.github/workflows/ci.yml`).

## Konfiguracja

Wartości domyślne są w `docker-compose.yml`. Własne ustaw w pliku `.env` obok niego (plik jest ignorowany przez git).

| Zmienna            | Do czego                                    | Domyślnie                  |
| ------------------ | ------------------------------------------- | --------------------------- |
| `DB_PASSWORD`    | hasło użytkownika bazy                    | `ether_dev`               |
| `JWT_KEY`        | klucz podpisywania tokenów (min. 32 znaki) | wartość deweloperska      |
| `ADMIN_EMAIL`    | e-mail konta administratora                 | `admin@etherflower.local` |
| `ADMIN_PASSWORD` | hasło konta administratora                 | `Admin12345`              |

Domyślne hasło administratora i klucz JWT są jawne w publicznym repozytorium, więc służą wyłącznie do pracy lokalnej. Przed jakimkolwiek innym użyciem ustaw własne.

API czyta także: `ConnectionStrings__Default`, `Storage__PdfPath` (folder z PDF), `FrontendUrl`. Frontend: `API_URL` (adres API widoczny z serwera SvelteKit), `ORIGIN`, `BODY_SIZE_LIMIT` (limit przesyłanych plików; domyślnie 512 KB, w compose 25 MB).

### Migracje

Wymagane: .NET 10 SDK i `dotnet-ef` w wersji zgodnej z EF Core. Baza musi działać (`docker compose up -d db`).

```bash
export ConnectionStrings__Default="Host=localhost;Port=5433;Database=etherflower;Username=ether;Password=ether_dev"
dotnet ef migrations add NazwaMigracji --project backend/EtherFlower.Infrastructure --startup-project backend/EtherFlower.Api --output-dir Data/Migrations
```

W PowerShellu zmienną ustawia się przez `$env:ConnectionStrings__Default = "..."`. Migracje stosują się same przy starcie API. Plików migracji nie wolno ręcznie zmieniać po zatwierdzeniu, a test `Model_has_no_pending_changes` przypomni o brakującej migracji.
