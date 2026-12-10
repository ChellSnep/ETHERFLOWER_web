using EtherFlower.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace EtherFlower.Infrastructure.Data.Seed;

/// <summary>Dane przykładowe. Wywoływane automatycznie przez EF Core po zastosowaniu migracji.</summary>
public static class DataSeeder
{
    public static async Task SeedAsync(EtherFlowerDbContext db, CancellationToken ct)
    {
        if (await db.Categories.AnyAsync(ct))
            return; // baza już zawiera dane

        var books = new Category { Name = "Podręczniki", Slug = "podreczniki" };
        var accessories = new Category { Name = "Akcesoria", Slug = "akcesoria" };
        var dice = new Category { Name = "Kości", Slug = "kosci" };
        db.Categories.AddRange(books, accessories, dice);

        db.Products.AddRange(
            new Product
            {
                Slug = "podrecznik-podstawowy", Name = "EtherFlower – Podręcznik Podstawowy",
                ShortDescription = "Pełne zasady, opis świata i bestiariusz w twardej oprawie.",
                Description = "Ponad 300 stron: tworzenie postaci, magia eteru, Sady Pierwszego Kwiatu, porady dla Mistrza Gry i gotowa kampania wprowadzająca.",
                Price = 189.00m, Stock = 40, Type = ProductType.Physical, Category = books,
                Images = [new ProductImage { Url = "/images/products/podrecznik.jpg", AltText = "Okładka podręcznika podstawowego" }]
            },
            new Product
            {
                Slug = "podrecznik-podstawowy-pdf", Name = "EtherFlower – Podręcznik Podstawowy (PDF)",
                ShortDescription = "Cyfrowa wersja podręcznika z interaktywnym spisem treści.",
                Description = "Ta sama zawartość co wydanie drukowane, z zakładkami i odnośnikami między rozdziałami.",
                Price = 79.00m, Stock = 0, Type = ProductType.Digital, Category = books
            },
            new Product
            {
                Slug = "ekran-mistrza-gry", Name = "Ekran Mistrza Gry",
                ShortDescription = "Czteroskrzydłowy ekran z najważniejszymi tabelami.",
                Description = "Od strony graczy ilustracja Wielkiego Kielicha, od strony MG tabele testów, stanów i przemian eteru.",
                Price = 69.00m, Stock = 25, Type = ProductType.Physical, Category = accessories
            },
            new Product
            {
                Slug = "talia-kart-kwiatow", Name = "Talia Kart Kwiatów",
                ShortDescription = "54 karty zaklęć i zdarzeń do szybkiego użycia przy stole.",
                Description = "Każda karta opisuje jeden Kwiat Eteru: jego efekt, koszt i sposób, w jaki może się wymknąć spod kontroli.",
                Price = 39.90m, Stock = 60, Type = ProductType.Physical, Category = accessories
            },
            new Product
            {
                Slug = "zestaw-kosci-eterycznych", Name = "Zestaw Kości Eterycznych",
                ShortDescription = "Siedem półprzezroczystych kości z zatopionymi płatkami.",
                Description = "Komplet k4–k20 oraz kość eteru z symbolami rozkwitu i więdnięcia używaną w mechanice magii.",
                Price = 49.90m, Stock = 100, Type = ProductType.Physical, Category = dice
            });

        db.LoreArticles.AddRange(
            new LoreArticle
            {
                Slug = "swiat-po-rozkwicie", Title = "Świat po Rozkwicie", Section = LoreSection.World, SortOrder = 1,
                Summary = "Jak eter wypełnił ziemię i dlaczego miasta budują się wokół kwiatów.",
                ContentMd = "## Rozkwit\n\nTrzy stulecia temu z głębi ziemi wyrosły pierwsze Kwiaty Eteru. Tam, gdzie zakwitły, pojawiła się magia – i ludzie, którzy nauczyli się ją zbierać."
            },
            new LoreArticle
            {
                Slug = "sady-i-krainy", Title = "Sady i krainy", Section = LoreSection.World, SortOrder = 2,
                Summary = "Najważniejsze regiony świata EtherFlower.",
                ContentMd = "## Sady Pierwszego Kwiatu\n\nNajstarsze ogrody eteru, strzeżone przez zakon Ogrodników. Wokół nich rozciągają się wolne miasta, pustkowia Zwiędłych i Morze Pyłków."
            },
            new LoreArticle
            {
                Slug = "podstawy-mechaniki", Title = "Podstawy mechaniki", Section = LoreSection.Rules, SortOrder = 1,
                Summary = "Testy, cechy i kość eteru w pigułce.",
                ContentMd = "## Test\n\nGracz rzuca kością cechy i kością eteru. Wynik cechy decyduje o sukcesie, a symbol na kości eteru – o tym, czy magia rozkwita, czy więdnie."
            },
            new LoreArticle
            {
                Slug = "klimat-gry", Title = "Klimat gry", Section = LoreSection.Atmosphere, SortOrder = 1,
                Summary = "Baśniowa przygoda z ceną za każdy cud.",
                ContentMd = "## Piękno i koszt\n\nEtherFlower to opowieść o zachwycie i stracie: każdy zebrany kwiat coś daje i coś zabiera. Gra nagradza ciekawość, ale pamięta o konsekwencjach."
            });

        db.Resources.AddRange(
            new Resource
            {
                Slug = "zasady-startowe", Title = "Zasady startowe", Type = ResourceType.Starter,
                Description = "Skrócone zasady, pięć gotowych postaci i przygoda na pierwszą sesję.",
                FileName = "etherflower-zasady-startowe.pdf", Version = "1.0"
            },
            new Resource
            {
                Slug = "karta-postaci", Title = "Karta postaci", Type = ResourceType.CharacterSheet,
                Description = "Edytowalna karta postaci do druku lub wypełniania na komputerze.",
                FileName = "etherflower-karta-postaci.pdf", Version = "1.0"
            },
            new Resource
            {
                Slug = "podstawowe-zasady", Title = "Podstawowe zasady", Type = ResourceType.Rules,
                Description = "Pełny rozdział mechaniki z podręcznika podstawowego.",
                FileName = "etherflower-podstawowe-zasady.pdf", Version = "1.0"
            });

        await db.SaveChangesAsync(ct);
    }
}
