using System;
using System.Text;

namespace Lab1;

class Program
{
    static void Main()
    {
        // Налаштування кодування для коректного виведення кирилиці в консолі
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        Console.Title = "Практична робота №1 | Варіант 1 | Корсак В. В. (4ПІ-24Б)";

        // === 1. Початкові дані програми ===
        // Масив заповнений типовими даними для зручності тестування
        int[] scores = [85, 92, 58, 74, 99, 63, 45, 90, 78, 60];

        // === 2. Головний цикл меню ===
        bool isRunning = true;
        while (isRunning)
        {
            PrintMenu();
            int choice = ReadInt("Ваш вибір: ", 0, 7);
            Console.WriteLine();

            // switch expression керує продовженням роботи програми
            isRunning = choice switch
            {
                1 => HandleAddScore(ref scores),
                2 => HandleShowScores(scores),
                3 => HandleShowAverage(scores),
                4 => HandleShowMinMax(scores),
                5 => HandleShowCategories(scores),
                6 => HandleClearScores(ref scores),
                7 => HandleGenerateRandomScores(ref scores),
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

    // === Відображення меню програми ===
    static void PrintMenu()
    {
        Console.WriteLine("\n========================================================");
        Console.WriteLine("    СИСТЕМА СТАТИСТИКИ РЕЗУЛЬТАТІВ ТЕСТУВАННЯ (ВАРІАНТ 1)");
        Console.WriteLine("========================================================");
        Console.WriteLine(" 1. Додати новий результат тестування");
        Console.WriteLine(" 2. Показати всі результати");
        Console.WriteLine(" 3. Показати середній бал");
        Console.WriteLine(" 4. Показати найвищий і найнижчий бал (з позиціями)");
        Console.WriteLine(" 5. Показати розподіл за категоріями оцінювання");
        Console.WriteLine(" 6. Очистити результати (тест граничного випадку)");
        Console.WriteLine(" 7. Згенерувати випадковий набір балів");
        Console.WriteLine(" 0. Вихід");
        Console.WriteLine("--------------------------------------------------------");
    }

    // === 3. Обробники пунктів меню ===

    static bool HandleAddScore(ref int[] scores)
    {
        Console.WriteLine("--- Додавання результату тестування ---");
        int newScore = ReadInt("Введіть бал студента (від 0 до 100): ", 0, 100);
        AddScore(ref scores, newScore);
        Console.WriteLine($"[Успішно] Бал {newScore} додано до масиву. Всього результатів: {scores.Length}.");
        return true;
    }

    static bool HandleShowScores(int[] scores)
    {
        Console.WriteLine("--- Усі результати тестування ---");
        if (scores.Length == 0)
        {
            Console.WriteLine("Немає даних.");
            return true;
        }

        Console.WriteLine($"Кількість результатів: {scores.Length}");
        Console.WriteLine("Список балів: " + string.Join(", ", scores));
        Console.WriteLine("\nДетальний список із категоріями:");
        for (int i = 0; i < scores.Length; i++)
        {
            Console.WriteLine($"  [{i + 1,2}] Позиція в масиві: {i,2} | Бал: {scores[i],3} -> Категорія: {GetGradeCategory(scores[i])}");
        }
        return true;
    }

    static bool HandleShowAverage(int[] scores)
    {
        Console.WriteLine("--- Середній бал ---");
        if (scores.Length == 0)
        {
            Console.WriteLine("Немає даних.");
            return true;
        }

        double average = CalculateAverage(scores);
        Console.WriteLine($"Кількість оцінок : {scores.Length}");
        Console.WriteLine($"Сума всіх балів  : {CalculateSum(scores)}");
        Console.WriteLine($"Середній бал     : {average:F2} балів");
        return true;
    }

    static bool HandleShowMinMax(int[] scores)
    {
        Console.WriteLine("--- Найвищий та найнижчий бал ---");
        if (scores.Length == 0)
        {
            Console.WriteLine("Немає даних.");
            return true;
        }

        int maxIndex = FindMaxIndex(scores);
        int minIndex = FindMinIndex(scores);

        Console.WriteLine($"Найвищий бал: {scores[maxIndex]} (індекс у масиві: {maxIndex}, порядковий номер: {maxIndex + 1})");
        Console.WriteLine($"Найнижчий бал: {scores[minIndex]} (індекс у масиві: {minIndex}, порядковий номер: {minIndex + 1})");
        return true;
    }

    static bool HandleShowCategories(int[] scores)
    {
        Console.WriteLine("--- Розподіл результатів за категоріями ---");
        if (scores.Length == 0)
        {
            Console.WriteLine("Немає даних.");
            return true;
        }

        int excellent = 0;    // >= 90
        int good = 0;         // 75-89
        int satisfactory = 0; // 60-74
        int fail = 0;         // < 60

        foreach (int s in scores)
        {
            string category = GetGradeCategory(s);
            switch (category)
            {
                case "відмінно":
                    excellent++;
                    break;
                case "добре":
                    good++;
                    break;
                case "задовільно":
                    satisfactory++;
                    break;
                default:
                    fail++;
                    break;
            }
        }

        int total = scores.Length;
        Console.WriteLine($"Загальна кількість оцінених робіт: {total}\n");
        Console.WriteLine($"  * «відмінно»    (90–100 балів): {excellent,3} студентів ({((double)excellent / total * 100):F1}%)");
        Console.WriteLine($"  * «добре»       (75–89 балів) : {good,3} студентів ({((double)good / total * 100):F1}%)");
        Console.WriteLine($"  * «задовільно»  (60–74 бали)  : {satisfactory,3} студентів ({((double)satisfactory / total * 100):F1}%)");
        Console.WriteLine($"  * «незадовільно»(< 60 балів)  : {fail,3} студентів ({((double)fail / total * 100):F1}%)");
        return true;
    }

    static bool HandleClearScores(ref int[] scores)
    {
        scores = [];
        Console.WriteLine("[Очищено] Усі результати видалено. Масив порожній (Length = 0).");
        Console.WriteLine("Тепер ви можете перевірити реакцію інших пунктів меню на відсутність даних.");
        return true;
    }

    static bool HandleGenerateRandomScores(ref int[] scores)
    {
        Console.WriteLine("--- Генерація випадкового набору балів ---");
        int count = ReadInt("Скільки результатів згенерувати (від 1 до 50): ", 1, 50);
        scores = new int[count];
        for (int i = 0; i < count; i++)
        {
            scores[i] = Random.Shared.Next(0, 101);
        }
        Console.WriteLine($"[Успішно] Згенеровано {count} випадкових результатів у діапазоні 0–100.");
        Console.WriteLine("Згенеровані бали: " + string.Join(", ", scores));
        return true;
    }

    static bool HandleExit()
    {
        Console.WriteLine("Роботу програми завершено. Гарного дня!");
        return false;
    }

    // === 4. «Робочі» методи (обчислювальна логіка) ===

    /// <summary>
    /// Динамічне додавання нового результату до масиву через Array.Resize
    /// </summary>
    static void AddScore(ref int[] values, int newScore)
    {
        Array.Resize(ref values, values.Length + 1);
        values[^1] = newScore;
    }

    /// <summary>
    /// Розрахунок середнього арифметичного значення балів
    /// </summary>
    static double CalculateAverage(int[] values)
    {
        if (values.Length == 0)
        {
            return 0.0;
        }
        int sum = CalculateSum(values);
        return (double)sum / values.Length;
    }

    /// <summary>
    /// Допоміжний метод підсумовування елементів масиву
    /// </summary>
    static int CalculateSum(int[] values)
    {
        int sum = 0;
        foreach (int v in values)
        {
            sum += v;
        }
        return sum;
    }

    /// <summary>
    /// Пошук індексу першого максимального елемента в масиві
    /// </summary>
    static int FindMaxIndex(int[] values)
    {
        if (values.Length == 0)
        {
            return -1;
        }
        int maxIdx = 0;
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] > values[maxIdx])
            {
                maxIdx = i;
            }
        }
        return maxIdx;
    }

    /// <summary>
    /// Пошук індексу першого мінімального елемента в масиві
    /// </summary>
    static int FindMinIndex(int[] values)
    {
        if (values.Length == 0)
        {
            return -1;
        }
        int minIdx = 0;
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] < values[minIdx])
            {
                minIdx = i;
            }
        }
        return minIdx;
    }

    /// <summary>
    /// Визначення словесної категорії оцінки через switch expression
    /// </summary>
    static string GetGradeCategory(int score) => score switch
    {
        >= 90 => "відмінно",
        >= 75 => "добре",
        >= 60 => "задовільно",
        _ => "незадовільно"
    };

    /// <summary>
    /// Безпечне введення цілого числа з консолі у заданому діапазоні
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
            Console.WriteLine($"[Помилка введення] Будь ласка, введіть ціле число в діапазоні від {min} до {max}.");
            Console.ResetColor();
        }
    }
}
