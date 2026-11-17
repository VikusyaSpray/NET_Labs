using System;
using System.Collections.Generic;

namespace Lab3;

/// <summary>
/// Узагальнений клас кошика інтернет-магазину з обмеженням типу where T : IPriced.
/// Демонструє роботу з generics, делегатами (Func, Action) та подіями (event EventHandler<TEventArgs>).
/// </summary>
public class Cart<T> where T : IPriced
{
    private readonly List<T> _items = new();

    // Необов'язкове правило розрахунку знижки:
    // якщо null — працює поведінка за замовчуванням (без знижки)
    private Func<decimal, decimal>? _discount;

    /// <summary>
    /// Подія за стандартним шаблоном .NET, що сповіщає підписників про зміну суми кошика
    /// </summary>
    public event EventHandler<TotalChangedEventArgs>? TotalChanged;

    /// <summary>
    /// Кількість товарів у кошику
    /// </summary>
    public int Count => _items.Count;

    /// <summary>
    /// Чи застосовано наразі правило знижки
    /// </summary>
    public bool HasDiscount => _discount is not null;

    /// <summary>
    /// Додати товар до кошика та сповістити про зміну суми
    /// </summary>
    public void Add(T item)
    {
        decimal oldTotal = GetTotal();
        _items.Add(item);
        decimal newTotal = GetTotal();
        OnTotalChanged(new TotalChangedEventArgs(oldTotal, newTotal));
    }

    /// <summary>
    /// Прибрати перший знайдений товар за назвою (без урахування регістру)
    /// </summary>
    public bool Remove(string name)
    {
        int index = _items.FindIndex(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
        if (index < 0)
        {
            return false;
        }

        decimal oldTotal = GetTotal();
        _items.RemoveAt(index);
        decimal newTotal = GetTotal();
        OnTotalChanged(new TotalChangedEventArgs(oldTotal, newTotal));
        return true;
    }

    /// <summary>
    /// Порахувати базову суму товарів без урахування знижки
    /// </summary>
    public decimal GetSubtotal()
    {
        decimal sum = 0m;
        foreach (T item in _items)
        {
            // Властивість Price доступна завдяки обмеженню where T : IPriced
            sum += item.Price;
        }
        return sum;
    }

    /// <summary>
    /// Порахувати підсумкову суму до сплати з урахуванням поточного правила знижки.
    /// Якщо правило не задано (_discount == null), повертається базова сума.
    /// </summary>
    public decimal GetTotal()
    {
        decimal subtotal = GetSubtotal();
        decimal finalTotal = _discount?.Invoke(subtotal) ?? subtotal;
        return Math.Max(0m, Math.Round(finalTotal, 2));
    }

    /// <summary>
    /// Задати або скасувати правило знижки (null — без знижки)
    /// </summary>
    public void SetDiscount(Func<decimal, decimal>? discount)
    {
        decimal oldTotal = GetTotal();
        _discount = discount;
        decimal newTotal = GetTotal();
        OnTotalChanged(new TotalChangedEventArgs(oldTotal, newTotal));
    }

    /// <summary>
    /// Виконати передану дію Action<T> для кожного елемента кошика
    /// </summary>
    public void ForEach(Action<T> action)
    {
        foreach (T item in _items)
        {
            action(item);
        }
    }

    /// <summary>
    /// Відфільтрувати елементи кошика за предикатом Func<T, bool>
    /// </summary>
    public List<T> FindAll(Func<T, bool> match)
    {
        var result = new List<T>();
        foreach (T item in _items)
        {
            if (match(item))
            {
                result.Add(item);
            }
        }
        return result;
    }

    /// <summary>
    /// Захищений віртуальний метод генерації події TotalChanged з безпечним викликом ?.Invoke
    /// </summary>
    protected virtual void OnTotalChanged(TotalChangedEventArgs e)
    {
        TotalChanged?.Invoke(this, e);
    }
}
