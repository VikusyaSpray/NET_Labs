using System;

namespace Lab2;

/// <summary>
/// Похідний клас "Коло".
/// Успадковує базовий клас Shape, інкапсулює радіус та перевизначає обчислення площі й периметра.
/// </summary>
public class Circle : Shape
{
    private double _radius;

    /// <summary>
    /// Радіус кола з валідацією на строго додатне значення у set
    /// </summary>
    public double Radius
    {
        get => _radius;
        set
        {
            if (value <= 0)
            {
                throw new InvalidShapeException($"Помилка: радіус кола має бути строго додатним числом (> 0). Отримано: {value}");
            }
            _radius = value;
        }
    }

    /// <summary>
    /// Основний конструктор кола із зазначенням радіуса
    /// </summary>
    public Circle(double radius) : base("Коло")
    {
        Radius = radius;
    }

    /// <summary>
    /// Перевантажений конструктор із можливістю вказати власну назву
    /// </summary>
    public Circle(double radius, string name) : base(name)
    {
        Radius = radius;
    }

    /// <summary>
    /// Конструктор за замовчуванням (одиничне коло з радіусом 1.0)
    /// </summary>
    public Circle() : this(1.0, "Одиничне коло")
    {
    }

    /// <summary>
    /// Перевизначення абстрактного методу обчислення площі: S = π * R^2
    /// </summary>
    public override double GetArea() => Math.PI * Radius * Radius;

    /// <summary>
    /// Перевизначення віртуального методу обчислення периметра (довжини кола): C = 2 * π * R
    /// </summary>
    public override double GetPerimeter() => 2 * Math.PI * Radius;

    /// <summary>
    /// Перевизначення виведення інформації про коло
    /// </summary>
    public override void PrintInfo()
    {
        Console.WriteLine($"  * [{Name,-12}] Радіус: {Radius,6:F2} | Площа: {GetArea(),8:F2} | Периметр (довжина): {GetPerimeter(),8:F2}");
    }
}
