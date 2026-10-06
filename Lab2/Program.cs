using System;
using System.Collections.Generic;
using System.Text;

namespace Lab2;

class Program
{
    static void Main()
    {
        // Налаштування кодування консолі для коректного виведення кирилиці
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Console.Title = "Практична робота №2 | Варіант 1 | Корсак В. В. (4ПІ-24Б)";

        // === 1. Поліморфна колекція об'єктів базового типу Shape ===
        // Заповнена типовими об'єктами для зручності перевірки та тестування
        List<Shape> shapes = GetInitialShapes();

        // === 2. Головний цикл меню застосунку ===
        bool isRunning = true;
        while (isRunning)
        {
            PrintMenu();
            int choice = ReadInt("Ваш вибір: ", 0, 6);
            Console.WriteLine();

            // switch expression керує продовженням роботи або виходом із програми
            isRunning = choice switch
            {
                1 => HandleAddShape(shapes),
                2 => HandleShowAll(shapes),
                3 => HandleSortByArea(shapes),
                4 => HandleShowTotalStats(shapes),
                5 => HandleClearCollection(shapes),
                6 => HandleResetToDefault(shapes),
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
    /// Генерація початкового набору геометричних фігур
    /// </summary>
    static List<Shape> GetInitialShapes() =>
    [
        new Circle(5.0),
        new Rectangle(4.0, 6.0),
        new Circle(2.5, "Мале коло"),
        new Rectangle(3.0), // Конструктор квадрата
        new Rectangle(7.5, 2.0)
    ];

    // === Відображення меню програми ===
    static void PrintMenu()
    {
        Console.WriteLine("\n========================================================");
        Console.WriteLine("    СИСТЕМА ОБЛІКУ ГЕОМЕТРИЧНИХ ФІГУР (ВАРІАНТ 1)");
        Console.WriteLine("========================================================");
        Console.WriteLine(" 1. Додати нову фігуру до колекції");
        Console.WriteLine(" 2. Показати всі фігури колекції (поліморфний вивід)");
        Console.WriteLine(" 3. Відсортувати фігури за площею (IComparable<Shape>)");
        Console.WriteLine(" 4. Показати сумарну площу та периметр колекції");
        Console.WriteLine(" 5. Очистити колекцію (тест граничного випадку)");
        Console.WriteLine(" 6. Відновити початковий набір фігур");
        Console.WriteLine(" 0. Вихід");
        Console.WriteLine("--------------------------------------------------------");
    }

    // === 3. Обробники пунктів меню ===

    static bool HandleAddShape(List<Shape> shapes)
    {
        Console.WriteLine("--- Додавання нової геометричної фігури ---");
        Console.WriteLine("Оберіть тип фігури:");
        Console.WriteLine("  1. Коло");
        Console.WriteLine("  2. Прямокутник");
        Console.WriteLine("  3. Квадрат");
        Console.WriteLine("  0. Скасувати");

        int type = ReadInt("Тип фігури: ", 0, 3);
        if (type == 0)
        {
            Console.WriteLine("Додавання фігури скасовано.");
            return true;
        }

        // Обробка створення об'єкта в блоці try/catch/finally
        try
        {
            Shape newShape = type switch
            {
                1 => CreateCircle(),
                2 => CreateRectangle(),
                3 => CreateSquare(),
                _ => throw new InvalidOperationException("Невідомий тип фігури.")
            };

            shapes.Add(newShape);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[Успішно] Фігуру «{newShape.Name}» додано! Площа = {newShape.GetArea():F2}, Периметр = {newShape.GetPerimeter():F2}. Всього фігур: {shapes.Count}.");
            Console.ResetColor();
        }
        catch (InvalidShapeException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Перехоплено InvalidShapeException]: {ex.Message}");
            Console.ResetColor();
        }
        catch (ArgumentException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Помилка аргументів]: {ex.Message}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Непередбачена помилка]: {ex.Message}");
            Console.ResetColor();
        }
        finally
        {
            Console.WriteLine("[Блок finally] Операцію створення фігури завершено.");
        }

        return true;
    }

    static Circle CreateCircle()
    {
        double radius = ReadDouble("Введіть радіус кола (R > 0): ");
        return new Circle(radius);
    }

    static Rectangle CreateRectangle()
    {
        double width = ReadDouble("Введіть ширину прямокутника (Width > 0): ");
        double height = ReadDouble("Введіть висоту прямокутника (Height > 0): ");
        return new Rectangle(width, height);
    }

    static Rectangle CreateSquare()
    {
        double side = ReadDouble("Введіть довжину сторони квадрата (Side > 0): ");
        return new Rectangle(side);
    }

    static bool HandleShowAll(List<Shape> shapes)
    {
        Console.WriteLine("--- Список усіх фігур колекції ---");
        if (shapes.Count == 0)
        {
            Console.WriteLine("Немає даних.");
            return true;
        }

        Console.WriteLine($"Загальна кількість фігур: {shapes.Count}");
        Console.WriteLine("--------------------------------------------------------------------------------");
        for (int i = 0; i < shapes.Count; i++)
        {
            Console.Write($"[{i + 1,2}] ");
            // Демонстрація динамічного поліморфізму:
            // віртуальний метод PrintInfo() викликається через базовий тип Shape
            shapes[i].PrintInfo();
        }
        Console.WriteLine("--------------------------------------------------------------------------------");
        return true;
    }

    static bool HandleSortByArea(List<Shape> shapes)
    {
        Console.WriteLine("--- Сортування фігур за площею (IComparable<Shape>) ---");
        if (shapes.Count == 0)
        {
            Console.WriteLine("Немає даних.");
            return true;
        }

        // List<T>.Sort() використовує реалізацію CompareTo інтерфейсу IComparable<Shape>
        shapes.Sort();

        Console.WriteLine("[Успішно] Фігури відсортовано за зростанням площі:");
        Console.WriteLine("--------------------------------------------------------------------------------");
        for (int i = 0; i < shapes.Count; i++)
        {
            Console.Write($"[{i + 1,2}] ");
            shapes[i].PrintInfo();
        }
        Console.WriteLine("--------------------------------------------------------------------------------");
        return true;
    }

    static bool HandleShowTotalStats(List<Shape> shapes)
    {
        Console.WriteLine("--- Сумарні показники колекції фігур ---");
        if (shapes.Count == 0)
        {
            Console.WriteLine("Немає даних.");
            return true;
        }

        double totalArea = 0.0;
        double totalPerimeter = 0.0;
        int circleCount = 0;
        int rectCount = 0;

        // Поліморфний обхід колекції фігур через foreach
        foreach (Shape s in shapes)
        {
            totalArea += s.GetArea();
            totalPerimeter += s.GetPerimeter();

            if (s is Circle)
            {
                circleCount++;
            }
            else if (s is Rectangle)
            {
                rectCount++;
            }
        }

        Console.WriteLine($"Кількість фігур у колекції: {shapes.Count} (Кіл: {circleCount}, Прямокутників/Квадратів: {rectCount})");
        Console.WriteLine($"Сумарна площа всіх фігур  : {totalArea:F2} кв. од.");
        Console.WriteLine($"Сумарний периметр фігур   : {totalPerimeter:F2} од.");
        Console.WriteLine($"Середня площа однієї фігури: {(totalArea / shapes.Count):F2} кв. од.");
        return true;
    }

    static bool HandleClearCollection(List<Shape> shapes)
    {
        shapes.Clear();
        Console.WriteLine("[Очищено] Усі фігури видалено з колекції (Count = 0).");
        Console.WriteLine("Тепер ви можете протестувати обробку граничного випадку при відсутності даних.");
        return true;
    }

    static bool HandleResetToDefault(List<Shape> shapes)
    {
        shapes.Clear();
        shapes.AddRange(GetInitialShapes());
        Console.WriteLine($"[Відновлено] Початковий набір із {shapes.Count} фігур успішно завантажено.");
        return true;
    }

    static bool HandleExit()
    {
        Console.WriteLine("Роботу програми завершено. Гарного дня!");
        return false;
    }

    // === 4. Допоміжні методи введення з валідацією ===

    /// <summary>
    /// Безпечне введення дробового числа з консолі
    /// </summary>
    static double ReadDouble(string prompt, double min = double.MinValue, double max = double.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            // Підтримка коми або крапки як десяткового роздільника
            if (!string.IsNullOrWhiteSpace(input))
            {
                input = input.Replace(',', '.');
            }

            if (double.TryParse(input, System.Globalization.CultureInfo.InvariantCulture, out double value)
                && value >= min && value <= max)
            {
                return value;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Помилка введення] Будь ласка, введіть числове значення.");
            Console.ResetColor();
        }
    }

    /// <summary>
    /// Безпечне введення цілого числа з консолі в заданому діапазоні
    /// </summary>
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
            Console.WriteLine($"[Помилка введення] Будь ласка, введіть ціле число від {min} до {max}.");
            Console.ResetColor();
        }
    }
}
