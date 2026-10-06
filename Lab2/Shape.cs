using System;

namespace Lab2;

/// <summary>
/// Абстрактний базовий клас геометричної фігури.
/// Реалізує інтерфейс IComparable<Shape> для порівняння та сортування фігур за площею.
/// </summary>
public abstract class Shape : IComparable<Shape>
{
    private string _name = string.Empty;

    /// <summary>
    /// Назва фігури з валідацією на непорожнє значення
    /// </summary>
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Назва фігури не може бути порожньою або складатись лише з пробілів.");
            }
            _name = value.Trim();
        }
    }

    /// <summary>
    /// Конструктор базового класу
    /// </summary>
    protected Shape(string name)
    {
        Name = name;
    }

    /// <summary>
    /// Абстрактний метод обчислення площі
    /// </summary>
    public abstract double GetArea();

    /// <summary>
    /// Віртуальний метод обчислення периметра
    /// </summary>
    public virtual double GetPerimeter() => 0.0;

    /// <summary>
    /// Віртуальний метод виведення інформації про фігуру
    /// </summary>
    public virtual void PrintInfo()
    {
        Console.WriteLine($"[{Name}] Площа = {GetArea():F2}, Периметр = {GetPerimeter():F2}");
    }

    /// <summary>
    /// Реалізація інтерфейсу IComparable<Shape> для сортування за площею (за зростанням)
    /// </summary>
    public int CompareTo(Shape? other)
    {
        if (other is null)
        {
            return 1;
        }
        return GetArea().CompareTo(other.GetArea());
    }
}
