using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;

namespace Lab4;

class Program
{
    // === 1. Стан програми: завантажені пропозиції магазинів ===
    private static List<Offer> _offers = new();

    // Налаштування JSON: форматування з відступами та підтримка читабельної кирилиці
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    // Друга колекція для Join — список бажань покупця (заповнена в коді)
    private static readonly List<WishItem> WishList = new()
    {
        new("Ноутбук ASUS VivoBook 15", 26000m),
        new("Смартфон Samsung Galaxy S24", 35500m),
        new("Навушники Sony WH-CH520", 2200m),
        new("Павербанк Baseus 20000mAh", 1500m),
        new("Смартфон iPhone 16 Pro Max", 60000m)
    };

    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Console.Title = "Практична робота №4 | Варіант 1 | Корсак В. В. (4ПІ-24Б)";

        bool isRunning = true;
        while (isRunning)
        {
            PrintMenu();
            int choice = ReadInt("Ваш вибір: ", 0, 8);
            Console.WriteLine();

            isRunning = choice switch
            {
                1 => await HandleLoadOffersAsync(parallel: true),
                2 => await HandleLoadOffersAsync(parallel: false),
                3 => HandleCheapestPerProduct(),
                4 => HandleCategoryStats(),
                5 => HandleSearchByPriceRange(),
                6 => HandleWishListMatches(),
                7 => await HandleSaveReportAsync(),
                8 => HandleAvailableEverywhere(),
                0 => HandleExit(),
                _ => true
            };

            if (isRunning)
            {
                Console.WriteLine("\nНатисніть Enter, щоб продовжити...");
                Console.ReadLine();
            }
        }
    }

    static void PrintMenu()
    {
        Console.WriteLine("\n======================================================================");
        Console.WriteLine("   ПОРІВНЯННЯ ЦІН В ІНТЕРНЕТ-МАГАЗИНАХ (ВАРІАНТ 1 | LINQ & ASYNC)");
        Console.WriteLine("======================================================================");
        Console.WriteLine($" Статус даних: {(_offers.Count > 0 ? $"Завантажено {_offers.Count} пропозицій із 3 магазинів" : "Не завантажено (оберіть п. 1 або 2)")}");
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine(" 1. Завантажити пропозиції (одночасно — Task.WhenAll)");
        Console.WriteLine(" 2. Завантажити пропозиції (послідовно — await по черзі)");
        Console.WriteLine(" 3. Найдешевша пропозиція кожного товару (GroupBy + MinBy)");
        Console.WriteLine(" 4. Статистика за категоріями (GroupBy + Min / Average / Max)");
        Console.WriteLine(" 5. Пошук у ціновому діапазоні (Where + OrderBy + ThenBy + Select)");
        Console.WriteLine(" 6. Список бажань покупця (Query-синтаксис із Join)");
        Console.WriteLine(" 7. Зберегти звіт у JSON-файл асинхронно (File.WriteAllTextAsync)");
        Console.WriteLine(" 8. Товари, наявні в усіх магазинах (додатковий запит)");
        Console.WriteLine(" 0. Вихід");
        Console.WriteLine("----------------------------------------------------------------------");
    }

    // === 2. Асинхронні джерела даних (імітація звернення до 3 магазинів) ===
    // Загалом 27 записів (по 9 з кожного магазину) для 9 товарів у 3 категоріях.
    // Граничний випадок: товар "Смартфон iPhone 16 Pro Max" має InStock = false у всіх магазинах.

    static async Task<List<Offer>> LoadTechnoMarketAsync()
    {
        await Task.Delay(2000); // Імітація затримки сервера 2.0 с

        return new List<Offer>
        {
            new("ТехноМаркет", "Ноутбук ASUS VivoBook 15", "Ноутбуки", 25499m, true),
            new("ТехноМаркет", "Ноутбук Lenovo IdeaPad Slim 5", "Ноутбуки", 29999m, true),
            new("ТехноМаркет", "Ноутбук Apple MacBook Air M3", "Ноутбуки", 54999m, false),
            new("ТехноМаркет", "Смартфон Samsung Galaxy S24", "Смартфони", 35999m, true),
            new("ТехноМаркет", "Смартфон Xiaomi Redmi Note 13", "Смартфони", 9499m, true),
            new("ТехноМаркет", "Смартфон iPhone 16 Pro Max", "Смартфони", 62999m, false), // Немає в жодному
            new("ТехноМаркет", "Навушники Sony WH-CH520", "Аксесуари", 1999m, true),
            new("ТехноМаркет", "Миша Logitech G102 Lightsync", "Аксесуари", 1199m, true),
            new("ТехноМаркет", "Павербанк Baseus 20000mAh", "Аксесуари", 1399m, true)
        };
    }

    static async Task<List<Offer>> LoadCyfraPlusAsync()
    {
        await Task.Delay(1500); // Імітація затримки сервера 1.5 с

        return new List<Offer>
        {
            new("ЦифраПлюс", "Ноутбук ASUS VivoBook 15", "Ноутбуки", 24999m, true),
            new("ЦифраПлюс", "Ноутбук Lenovo IdeaPad Slim 5", "Ноутбуки", 28500m, false),
            new("ЦифраПлюс", "Ноутбук Apple MacBook Air M3", "Ноутбуки", 53500m, true),
            new("ЦифраПлюс", "Смартфон Samsung Galaxy S24", "Смартфони", 34999m, true),
            new("ЦифраПлюс", "Смартфон Xiaomi Redmi Note 13", "Смартфони", 9799m, true),
            new("ЦифраПлюс", "Смартфон iPhone 16 Pro Max", "Смартфони", 61500m, false), // Немає в жодному
            new("ЦифраПлюс", "Навушники Sony WH-CH520", "Аксесуари", 2150m, true),
            new("ЦифраПлюс", "Миша Logitech G102 Lightsync", "Аксесуари", 1099m, true),
            new("ЦифраПлюс", "Павербанк Baseus 20000mAh", "Аксесуари", 1450m, false)
        };
    }

    static async Task<List<Offer>> LoadElectroSvitAsync()
    {
        await Task.Delay(1000); // Імітація затримки сервера 1.0 с

        return new List<Offer>
        {
            new("Електросвіт", "Ноутбук ASUS VivoBook 15", "Ноутбуки", 25999m, true),
            new("Електросвіт", "Ноутбук Lenovo IdeaPad Slim 5", "Ноутбуки", 29200m, true),
            new("Електросвіт", "Ноутбук Apple MacBook Air M3", "Ноутбуки", 52999m, true),
            new("Електросвіт", "Смартфон Samsung Galaxy S24", "Смартфони", 34999m, true),
            new("Електросвіт", "Смартфон Xiaomi Redmi Note 13", "Смартфони", 9299m, false),
            new("Електросвіт", "Смартфон iPhone 16 Pro Max", "Смартфони", 61999m, false), // Немає в жодному
            new("Електросвіт", "Навушники Sony WH-CH520", "Аксесуари", 1999m, true),
            new("Електросвіт", "Миша Logitech G102 Lightsync", "Аксесуари", 1150m, true),
            new("Електросвіт", "Павербанк Baseus 20000mAh", "Аксесуари", 1350m, true)
        };
    }

    // === 3. Обробники пунктів меню ===

    /// <summary>
    /// Пункти 1 та 2: Одночасне (Task.WhenAll) або послідовне (await по черзі) завантаження зі Stopwatch
    /// </summary>
    static async Task<bool> HandleLoadOffersAsync(bool parallel)
    {
        string modeName = parallel
            ? "ОДНОЧАСНЕ (Task.WhenAll: 3 сервери паралельно)"
            : "ПОСЛІДОВНЕ (await по черзі для кожного сервера)";

        Console.WriteLine($"--- Завантаження пропозицій: {modeName} ---");
        Console.WriteLine("Опитування серверів «ТехноМаркет» (2.0 с), «ЦифраПлюс» (1.5 с), «Електросвіт» (1.0 с)...");

        var sw = Stopwatch.StartNew();
        List<Offer>[] parts;

        if (parallel)
        {
            // Усі три запити запускаються одночасно; загальний час ≈ найдовшому (≈ 2000 мс)
            parts = await Task.WhenAll(
                LoadTechnoMarketAsync(),
                LoadCyfraPlusAsync(),
                LoadElectroSvitAsync());
        }
        else
        {
            // Кожен наступний запит чекає завершення попереднього (2000 + 1500 + 1000 ≈ 4500 мс)
            List<Offer> a = await LoadTechnoMarketAsync();
            List<Offer> b = await LoadCyfraPlusAsync();
            List<Offer> c = await LoadElectroSvitAsync();
            parts = new[] { a, b, c };
        }

        sw.Stop();

        // SelectMany розгортає масив списків в одну зведену колекцію List<Offer>
        _offers = parts.SelectMany(p => p).ToList();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[Успішно] Завантажено пропозицій: {_offers.Count} шт. Час виконання: {sw.ElapsedMilliseconds} мс.");
        Console.ResetColor();
        return true;
    }

    /// <summary>
    /// Пункт 3: Найдешевша пропозиція кожного товару (лише серед наявних) з обробкою граничного випадку
    /// </summary>
    static bool HandleCheapestPerProduct()
    {
        Console.WriteLine("--- Найдешевша пропозиція кожного товару (серед наявних) ---");
        if (!EnsureDataLoaded())
        {
            return true;
        }

        var cheapestPerProduct = _offers
            .GroupBy(o => new { o.Product, o.Category })
            .OrderBy(g => g.Key.Category)
            .ThenBy(g => g.Key.Product)
            .Select(g =>
            {
                bool hasInStock = g.Any(o => o.InStock);
                Offer? cheapest = g.Where(o => o.InStock).MinBy(o => o.Price);
                return new
                {
                    g.Key.Product,
                    g.Key.Category,
                    HasInStock = hasInStock,
                    CheapestShop = cheapest?.Shop ?? "—",
                    MinPrice = cheapest?.Price ?? 0m
                };
            })
            .ToList();

        Console.WriteLine("----------------------------------------------------------------------------------------");
        Console.WriteLine($" {"Товар",-32} | {"Категорія",-11} | {"Магазин",-14} | {"Найнижча ціна",-18}");
        Console.WriteLine("----------------------------------------------------------------------------------------");

        foreach (var item in cheapestPerProduct)
        {
            if (item.HasInStock)
            {
                Console.WriteLine($" {item.Product,-32} | {item.Category,-11} | {item.CheapestShop,-14} | {item.MinPrice,10:F2} грн");
            }
            else
            {
                // Граничний випадок: товару немає в наявності в жодному магазині
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($" {item.Product,-32} | {item.Category,-11} | {"—",-14} | немає в наявності");
                Console.ResetColor();
            }
        }

        Console.WriteLine("----------------------------------------------------------------------------------------");
        return true;
    }

    /// <summary>
    /// Пункт 4: Статистика за категоріями (кількість пропозицій, мінімальна, середня і максимальна ціна)
    /// </summary>
    static bool HandleCategoryStats()
    {
        Console.WriteLine("--- Статистика цін за категоріями товарів ---");
        if (!EnsureDataLoaded())
        {
            return true;
        }

        var stats = _offers
            .GroupBy(o => o.Category)
            .Select(g => new
            {
                Category = g.Key,
                TotalCount = g.Count(),
                InStockCount = g.Count(o => o.InStock),
                MinPrice = g.Min(o => o.Price),
                AvgPrice = g.Average(o => o.Price),
                MaxPrice = g.Max(o => o.Price)
            })
            .OrderByDescending(s => s.AvgPrice)
            .ToList();

        Console.WriteLine("-----------------------------------------------------------------------------------------------");
        Console.WriteLine($" {"Категорія",-12} | {"Пропозицій (наявні)",-20} | {"Мін. ціна",-14} | {"Сер. ціна",-14} | {"Макс. ціна",-14}");
        Console.WriteLine("-----------------------------------------------------------------------------------------------");

        foreach (var s in stats)
        {
            string countInfo = $"{s.TotalCount} ({s.InStockCount} в наявн.)";
            Console.WriteLine($" {s.Category,-12} | {countInfo,-20} | {s.MinPrice,10:F2} грн | {s.AvgPrice,10:F2} грн | {s.MaxPrice,10:F2} грн");
        }

        Console.WriteLine("-----------------------------------------------------------------------------------------------");
        return true;
    }

    /// <summary>
    /// Пункт 5: Пошук наявних пропозицій у ціновому діапазоні (Where + OrderBy + ThenBy + Select в анонімний тип)
    /// </summary>
    static bool HandleSearchByPriceRange()
    {
        Console.WriteLine("--- Пошук наявних пропозицій у ціновому діапазоні ---");
        if (!EnsureDataLoaded())
        {
            return true;
        }

        decimal minPrice = ReadDecimal("Введіть мінімальну ціну (грн): ", 0m, 1_000_000m);
        decimal maxPrice = ReadDecimal("Введіть максимальну ціну (грн): ", 0m, 1_000_000m);

        if (minPrice > maxPrice)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Помилка] Мінімальна ціна ({minPrice:F2} грн) не може перевищувати максимальну ({maxPrice:F2} грн).");
            Console.ResetColor();
            return true;
        }

        // Сортування за ціною (OrderBy), а за однакової ціни — за назвою магазину (ThenBy),
        // із проєкцією в анонімний тип
        var found = _offers
            .Where(o => o.InStock && o.Price >= minPrice && o.Price <= maxPrice)
            .OrderBy(o => o.Price)
            .ThenBy(o => o.Shop)
            .Select(o => new { o.Product, o.Category, o.Shop, o.Price })
            .ToList();

        if (!found.Any())
        {
            Console.WriteLine($"Наявних пропозицій у діапазоні від {minPrice:F2} до {maxPrice:F2} грн не знайдено.");
            return true;
        }

        Console.WriteLine($"\nЗнайдено наявних пропозицій: {found.Count}");
        Console.WriteLine("----------------------------------------------------------------------------------");
        Console.WriteLine($" {"Ціна",-14} | {"Магазин",-14} | {"Товар",-32} | {"Категорія",-11}");
        Console.WriteLine("----------------------------------------------------------------------------------");

        foreach (var item in found)
        {
            Console.WriteLine($" {item.Price,10:F2} грн | {item.Shop,-14} | {item.Product,-32} | {item.Category,-11}");
        }

        Console.WriteLine("----------------------------------------------------------------------------------");
        return true;
    }

    /// <summary>
    /// Пункт 6: Список бажань — Join за назвою товару в query-синтаксисі
    /// </summary>
    static bool HandleWishListMatches()
    {
        Console.WriteLine("--- Підбір пропозицій за списком бажань покупця (Join у Query-синтаксисі) ---");
        if (!EnsureDataLoaded())
        {
            return true;
        }

        Console.WriteLine("Поточний список бажань покупця:");
        foreach (WishItem w in WishList)
        {
            Console.WriteLine($"  * {w.Product,-32} (бажана ціна до: {w.MaxPrice:F2} грн)");
        }
        Console.WriteLine();

        // Запит у query-синтаксисі з join за назвою товару згідно з рекомендаціями методички
        var matchingOffers =
            (from w in WishList
             join o in _offers on w.Product equals o.Product
             where o.InStock && o.Price <= w.MaxPrice
             orderby w.Product, o.Price, o.Shop
             select new
             {
                 w.Product,
                 w.MaxPrice,
                 o.Shop,
                 o.Price,
                 Savings = w.MaxPrice - o.Price
             })
            .ToList();

        if (!matchingOffers.Any())
        {
            Console.WriteLine("Жодної наявної пропозиції в межах бажаного бюджету не знайдено.");
            return true;
        }

        Console.WriteLine("Підходящі наявні пропозиції у магазинах:");
        Console.WriteLine("------------------------------------------------------------------------------------------------");
        Console.WriteLine($" {"Товар",-32} | {"Магазин",-14} | {"Ціна магазину",-15} | {"Ліміт",-12} | {"Економія",-10}");
        Console.WriteLine("------------------------------------------------------------------------------------------------");

        foreach (var m in matchingOffers)
        {
            Console.WriteLine($" {m.Product,-32} | {m.Shop,-14} | {m.Price,11:F2} грн | {m.MaxPrice,8:F0} грн | {m.Savings,6:F2} грн");
        }

        Console.WriteLine("------------------------------------------------------------------------------------------------");
        return true;
    }

    /// <summary>
    /// Пункт 7: Асинхронне збереження підсумкового звіту (найдешевша пропозиція кожного товару) у JSON-файл
    /// </summary>
    static async Task<bool> HandleSaveReportAsync()
    {
        Console.WriteLine("--- Асинхронне збереження звіту у JSON-файл ---");
        if (!EnsureDataLoaded())
        {
            return true;
        }

        var report = _offers
            .GroupBy(o => new { o.Product, o.Category })
            .OrderBy(g => g.Key.Category)
            .ThenBy(g => g.Key.Product)
            .Select(g =>
            {
                Offer? cheapest = g.Where(o => o.InStock).MinBy(o => o.Price);
                return new
                {
                    Product = g.Key.Product,
                    Category = g.Key.Category,
                    Status = cheapest is not null ? "В наявності" : "немає в наявності",
                    CheapestShop = cheapest?.Shop ?? "немає в наявності",
                    BestPrice = cheapest?.Price
                };
            })
            .ToList();

        string fileName = "cheapest_offers_report.json";
        string json = JsonSerializer.Serialize(report, JsonOptions);

        try
        {
            await File.WriteAllTextAsync(fileName, json, Encoding.UTF8);
            string fullPath = Path.GetFullPath(fileName);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[Успішно] Звіт із {report.Count} позицій збережено у файл: {fullPath}");
            Console.ResetColor();
            Console.WriteLine("\nПопередній перегляд JSON-звіту (перші рядки):");
            string[] lines = json.Split(Environment.NewLine);
            foreach (string line in lines.Take(16))
            {
                Console.WriteLine("  " + line);
            }
            if (lines.Length > 16)
            {
                Console.WriteLine("  ...");
            }
        }
        catch (IOException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Помилка запису файлу IOException] Не вдалося зберегти звіт: {ex.Message}");
            Console.ResetColor();
        }

        return true;
    }

    /// <summary>
    /// Пункт 8 (додатковий): Товари, які є в наявності в усіх магазинах одночасно
    /// </summary>
    static bool HandleAvailableEverywhere()
    {
        Console.WriteLine("--- Товари, наявні в усіх магазинах ---");
        if (!EnsureDataLoaded())
        {
            return true;
        }

        int totalShops = _offers.Select(o => o.Shop).Distinct().Count();

        var availableInAll = _offers
            .Where(o => o.InStock)
            .GroupBy(o => o.Product)
            .Where(g => g.Select(o => o.Shop).Distinct().Count() == totalShops)
            .Select(g => new
            {
                Product = g.Key,
                MinPrice = g.Min(o => o.Price),
                MaxPrice = g.Max(o => o.Price),
                ShopsCount = g.Count()
            })
            .OrderBy(x => x.Product)
            .ToList();

        Console.WriteLine($"Усього магазинів у вибірці: {totalShops}. Товарів, наявних у кожному з них: {availableInAll.Count}");
        foreach (var item in availableInAll)
        {
            Console.WriteLine($"  * {item.Product,-32} | Діапазон цін: {item.MinPrice:F2} – {item.MaxPrice:F2} грн");
        }

        return true;
    }

    static bool HandleExit()
    {
        Console.WriteLine("Роботу сервісу порівняння цін завершено. Гарного дня!");
        return false;
    }

    // === 4. Допоміжні методи валідації ===

    static bool EnsureDataLoaded()
    {
        if (_offers.Count > 0)
        {
            return true;
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Немає даних. Спочатку завантажте пропозиції магазинів (пункт 1 або 2).");
        Console.ResetColor();
        return false;
    }

    static decimal ReadDecimal(string prompt, decimal min = decimal.MinValue, decimal max = decimal.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                input = input.Replace(',', '.');
            }

            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value)
                && value >= min && value <= max)
            {
                return value;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Помилка введення] Введіть коректне число від {min} до {max}.");
            Console.ResetColor();
        }
    }

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Помилка введення] Введіть ціле число від {min} до {max}.");
            Console.ResetColor();
        }
    }
}
