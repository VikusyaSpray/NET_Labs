using System;

namespace Lab3;

/// <summary>
/// Інтерфейс сутності, що має назву та ціну.
/// Використовується як обмеження типу-параметра (where T : IPriced) для кошика Cart<T>.
/// </summary>
public interface IPriced
{
    string Name { get; }
    decimal Price { get; }
}
