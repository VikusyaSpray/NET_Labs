using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Lab3;

class Program
{
    // Поріг для безкоштовної доставки (1000 грн за умовою варіанта 1)
    private const decimal FreeShippingThreshold = 1000m;

    // Словник промокодів: ключ — код, значення — лямбда-вираз Func<decimal, decimal>
    private static readonly Dictionary<string, Func<decimal, decimal>> PromoCodes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["SALE10"] = total => total * 0.9m,
            ["MINUS100"] = total => Math.Max(total - 100m, 0m),
            ["BIG20"] = total => total >= 2000m ? total * 0.8m : total
        };

    // Опис промокодів для зручного відображення у меню
    private static readonly Dictionary<string, string> PromoDescriptions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["SALE10"] = "Знижка 10% на будь-яку суму",
            ["MINUS100"] = "Мінус 100 грн від суми замовлення",
            ["BIG20"] = "Знижка 20% при замовленні на суму від 2000 грн"
        };

    private static string _activeDiscountName = "Немає (за замовчуванням)";

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Console.Title = "Практична робота №3 | Варіант 1 | Корсак В. В. (4ПІ-24Б)";

        // === 1. Створення узагальненого кошика Cart<Product> та початкове наповнення ===
        var cart = new Cart<Product>();
        SeedInitialProducts(cart);

        // === 2. Підписка обробників на подію TotalChanged (після початкового заповнення) ===
        // Підписник 1 — іменований метод (виводить стару та нову суму)
        cart.TotalChanged += LogTotalChanged;

        // Підписник 2 — лямбда-вираз (перевіряє умову безкоштовної доставки від 1000 грн)
        cart.TotalChanged += (sender, e) =>
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            if (e.NewTotal >= FreeShippingThreshold)
            {
                Console.WriteLine($"  [Доставка] Сума: {e.NewTotal:F2} грн. Доставка безкоштовна!");
            }
            else
            {
                decimal remaining = FreeShippingThreshold - e.NewTotal;
                Console.WriteLine($"  [Доставка] Сума: {e.NewTotal:F2} грн. До безкоштовної доставки: {remaining:F2} грн.");
            }
            Console.ResetColor();
        };

        // === 3. Головний цикл консольного меню ===
        bool isRunning = true;
        while (isRunning)
        {
            PrintMenu(cart);
            int choice = ReadInt("Ваш вибір: ", 0, 7);
            Console.WriteLine();

            isRunning = choice switch
            {
                1 => HandleAddProduct(cart),
                2 => HandleRemoveProduct(cart),
                3 => HandleShowCart(cart),
                4 => HandleApplyPromoCode(cart),
                5 => HandleCancelDiscount(cart),
                6 => HandleCustomDiscountClosure(cart),
                7 => HandleFilterProductsDemo(cart),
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

    /// <summary>
    /// Початкове заповнення кошика товарами у коді
    /// </summary>
    static void SeedInitialProducts(Cart<Product> cart)
    {
        cart.Add(new Product("Навушники Sony WH-CH520", 800m, "Аудіо"));
        cart.Add(new Product("Захисний чохол Silicone", 300m, "Аксесуари"));
        cart.Add(new Product("Кабель USB Type-C 1.5м", 250m, "Кабелі"));
    }

    // === 4. Підписник 1 на подію TotalChanged — іменований метод ===
    static void LogTotalChanged(object? sender, TotalChangedEventArgs e)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"  [Подія TotalChanged] Стара сума: {e.OldTotal:F2} грн -> Нова сума: {e.NewTotal:F2} грн");
        Console.ResetColor();
    }

    static void PrintMenu(Cart<Product> cart)
    {
        Console.WriteLine("\n================================================================");
        Console.WriteLine("       КОШИК ІНТЕРНЕТ-МАГАЗИНУ (ВАРІАНТ 1 | GENERICS & EVENTS)");
        Console.WriteLine("================================================================");
        Console.WriteLine($" Товарів у кошику: {cart.Count} | Поточне правило: {_activeDiscountName}");
        Console.WriteLine($" Базова сума: {cart.GetSubtotal():F2} грн | До сплати: {cart.GetTotal():F2} грн");
        Console.WriteLine("----------------------------------------------------------------");
        Console.WriteLine(" 1. Додати товар до кошика");
        Console.WriteLine(" 2. Прибрати товар за назвою");
        Console.WriteLine(" 3. Показати вміст кошика та суму до сплати");
        Console.WriteLine(" 4. Ввести промокод (SALE10, MINUS100, BIG20)");
        Console.WriteLine(" 5. Скасувати промокод / знижку");
        Console.WriteLine(" 6. Задати персональну знижку % (демонстрація замикання)");
        Console.WriteLine(" 7. Фільтрація товарів (іменований метод vs лямбда-вираз)");
        Console.WriteLine(" 0. Вихід");
        Console.WriteLine("----------------------------------------------------------------");
    }

    // === 5. Обробники пунктів меню ===

    static bool HandleAddProduct(Cart<Product> cart)
    {
        Console.WriteLine("--- Додавання нового товару ---");
        string name = ReadNonEmpty("Введіть назву товару: ");
        string category = ReadNonEmpty("Введіть категорію товару: ");
        decimal price = ReadDecimal("Введіть ціну товару (грн, > 0): ", 0.01m, 1_000_000m);

        var product = new Product(name, price, category);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[Успішно] Додаємо товар «{product.Name}» ({product.Price:F2} грн)...");
        Console.ResetColor();

        // Виклик Add автоматично спричиняє подію TotalChanged
        cart.Add(product);
        return true;
    }

    static bool HandleRemoveProduct(Cart<Product> cart)
    {
        Console.WriteLine("--- Видалення товару з кошика ---");
        if (cart.Count == 0)
        {
            Console.WriteLine("Кошик порожній. Немає товарів для видалення.");
            return true;
        }

        string name = ReadNonEmpty("Введіть точну назву товару для видалення: ");
        bool removed = cart.Remove(name);

        if (removed)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[Успішно] Товар «{name}» прибрано з кошика.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Помилка] Товар із назвою «{name}» не знайдено у кошику.");
            Console.ResetColor();
        }

        return true;
    }

    static bool HandleShowCart(Cart<Product> cart)
    {
        Console.WriteLine("--- Вміст кошика інтернет-магазину ---");
        if (cart.Count == 0)
        {
            Console.WriteLine("Кошик порожній (немає даних).");
            return true;
        }

        Console.WriteLine("-------------------------------------------------------------------------");
        int index = 1;
        // Використання методу ForEach(Action<T>) із лямбда-виразом та захопленням лічильника index
        cart.ForEach(item =>
        {
            Console.WriteLine($" [{index++,2}] {item}");
        });
        Console.WriteLine("-------------------------------------------------------------------------");

        decimal subtotal = cart.GetSubtotal();
        decimal total = cart.GetTotal();
        decimal saved = subtotal - total;

        Console.WriteLine($" Загальна кількість позицій : {cart.Count}");
        Console.WriteLine($" Сума без знижки            : {subtotal:F2} грн");
        Console.WriteLine($" Активне правило знижки     : {_activeDiscountName}");
        Console.WriteLine($" Економія (сума знижки)     : {saved:F2} грн");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($" РАЗОМ ДО СПЛАТИ            : {total:F2} грн");
        Console.ResetColor();

        return true;
    }

    static bool HandleApplyPromoCode(Cart<Product> cart)
    {
        Console.WriteLine("--- Застосування промокоду ---");
        Console.WriteLine("Доступні промокоди магазину:");
        foreach (var kvp in PromoDescriptions)
        {
            Console.WriteLine($"  * {kvp.Key,-10} — {kvp.Value}");
        }

        string code = ReadNonEmpty("Введіть промокод: ").ToUpperInvariant();

        if (PromoCodes.TryGetValue(code, out Func<decimal, decimal>? discountRule))
        {
            _activeDiscountName = $"Промокод {code} ({PromoDescriptions[code]})";
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[Успішно] Промокод «{code}» активовано!");
            Console.ResetColor();

            // Передача делегата в SetDiscount спричиняє подію TotalChanged
            cart.SetDiscount(discountRule);
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Помилка] Невідомий промокод «{code}». Правило знижки не змінено.");
            Console.ResetColor();
        }

        return true;
    }

    static bool HandleCancelDiscount(Cart<Product> cart)
    {
        Console.WriteLine("--- Скасування промокоду ---");
        _activeDiscountName = "Немає (за замовчуванням)";
        Console.WriteLine("Правило знижки скинуто до стандартного (SetDiscount(null)).");
        cart.SetDiscount(null);
        return true;
    }

    static bool HandleCustomDiscountClosure(Cart<Product> cart)
    {
        Console.WriteLine("--- Персональна знижка (демонстрація замикання / closure) ---");
        decimal percent = ReadDecimal("Введіть відсоток персональної знижки (1 - 50): ", 1m, 50m);

        // Лямбда-вираз захоплює локальну змінну percent (замикання / closure)
        Func<decimal, decimal> customRule = total => total * (1m - percent / 100m);

        _activeDiscountName = $"Персональна знижка {percent:F0}% (замикання)";
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[Успішно] Встановлено правило зі знижкою {percent:F0}%!");
        Console.ResetColor();

        cart.SetDiscount(customRule);
        return true;
    }

    // Іменований метод для демонстрації порівняння з лямбда-виразом
    static bool IsPremiumProduct(Product p) => p.Price >= 500m;

    static bool HandleFilterProductsDemo(Cart<Product> cart)
    {
        Console.WriteLine("--- Пошук товарів (Іменований метод vs Лямбда-вираз) ---");
        if (cart.Count == 0)
        {
            Console.WriteLine("Кошик порожній (немає даних).");
            return true;
        }

        // 1. Виклик FindAll з іменованим методом
        List<Product> premiumByMethod = cart.FindAll(IsPremiumProduct);
        Console.WriteLine($"\n1) Товари від 500 грн (через іменований метод IsPremiumProduct): знайдено {premiumByMethod.Count}");
        foreach (Product p in premiumByMethod)
        {
            Console.WriteLine($"   - {p}");
        }

        // 2. Виклик FindAll з лямбда-виразом та замиканням введеної ціни
        decimal minPrice = ReadDecimal("\nВведіть мінімальну ціну для пошуку через лямбда-вираз (грн): ", 0m, 1_000_000m);
        List<Product> foundByLambda = cart.FindAll(p => p.Price >= minPrice);

        Console.WriteLine($"2) Товари від {minPrice:F2} грн (через лямбду p => p.Price >= minPrice): знайдено {foundByLambda.Count}");
        foreach (Product p in foundByLambda)
        {
            Console.WriteLine($"   - {p}");
        }

        return true;
    }

    static bool HandleExit()
    {
        Console.WriteLine("Роботу з кошиком завершено. Гарних покупок!");
        return false;
    }

    // === 6. Допоміжні методи введення з валідацією ===

    static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[Помилка введення] Значення не може бути порожнім.");
            Console.ResetColor();
        }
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
