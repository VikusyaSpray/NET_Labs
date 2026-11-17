using System;

namespace Lab3;

/// <summary>
/// Клас товару інтернет-магазину, що реалізує інтерфейс IPriced.
/// </summary>
public class Product : IPriced
{
    private string _name = string.Empty;
    private decimal _price;

    /// <summary>
    /// Назва товару з валідацією на непорожній рядок
    /// </summary>
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Назва товару не може бути порожньою.");
            }
            _name = value.Trim();
        }
    }

    /// <summary>
    /// Ціна товару з валідацією на додатне значення
    /// </summary>
    public decimal Price
    {
        get => _price;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Ціна товару має бути більшою за 0 грн.");
            }
            _price = value;
        }
    }

    /// <summary>
    /// Категорія товару (додаткова інформація)
    /// </summary>
    public string Category { get; set; }

    public Product(string name, decimal price, string category = "Загальна")
    {
        Name = name;
        Price = price;
        Category = string.IsNullOrWhiteSpace(category) ? "Загальна" : category.Trim();
    }

    public override string ToString() => $"{Name,-28} | Категорія: {Category,-14} | Ціна: {Price,8:F2} грн";
}
