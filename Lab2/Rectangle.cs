using System;

namespace Lab2;

/// <summary>
/// Похідний клас "Прямокутник".
/// Успадковує базовий клас Shape, інкапсулює ширину та висоту, перевизначає обчислення площі й периметра.
/// </summary>
public class Rectangle : Shape
{
    private double _width;
    private double _height;

    /// <summary>
    /// Ширина прямокутника з валідацією на додатне значення
    /// </summary>
    public double Width
    {
        get => _width;
        set
        {
            if (value <= 0)
            {
                throw new InvalidShapeException($"Помилка: ширина прямокутника має бути строго додатним числом (> 0). Отримано: {value}");
            }
            _width = value;
        }
    }

    /// <summary>
    /// Висота прямокутника з валідацією на додатне значення
    /// </summary>
    public double Height
    {
        get => _height;
        set
        {
            if (value <= 0)
            {
                throw new InvalidShapeException($"Помилка: висота прямокутника має бути строго додатним числом (> 0). Отримано: {value}");
            }
            _height = value;
        }
    }

    /// <summary>
    /// Основний конструктор прямокутника із зазначенням ширини та висоти
    /// </summary>
    public Rectangle(double width, double height) : base("Прямокутник")
    {
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Перевантажений конструктор із власною назвою
    /// </summary>
    public Rectangle(double width, double height, string name) : base(name)
    {
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Перевантажений конструктор для квадрата (однакова сторона)
    /// </summary>
    public Rectangle(double side) : this(side, side, "Квадрат")
    {
    }

    /// <summary>
    /// Перевизначення абстрактного методу обчислення площі: S = a * b
    /// </summary>
    public override double GetArea() => Width * Height;

    /// <summary>
    /// Перевизначення віртуального методу обчислення периметра: P = 2 * (a + b)
    /// </summary>
    public override double GetPerimeter() => 2 * (Width + Height);

    /// <summary>
    /// Перевизначення виведення інформації про прямокутник
    /// </summary>
    public override void PrintInfo()
    {
        Console.WriteLine($"  * [{Name,-12}] Ширина: {Width,5:F2}, Висота: {Height,5:F2} | Площа: {GetArea(),8:F2} | Периметр: {GetPerimeter(),8:F2}");
    }
}
