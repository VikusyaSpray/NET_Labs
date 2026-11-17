namespace Lab4;

/// <summary>
/// Запис (record) пропозиції інтернет-магазину.
/// </summary>
/// <param name="Shop">Назва магазину</param>
/// <param name="Product">Назва товару</param>
/// <param name="Category">Категорія товару («Ноутбуки», «Смартфони», «Аксесуари»)</param>
/// <param name="Price">Ціна товару (грн)</param>
/// <param name="InStock">Чи є товар у наявності</param>
public record Offer(string Shop, string Product, string Category, decimal Price, bool InStock);

/// <summary>
/// Запис (record) позиції списку бажань покупця.
/// </summary>
/// <param name="Product">Назва бажаного товару</param>
/// <param name="MaxPrice">Максимальна ціна, яку покупець готовий заплатити (грн)</param>
public record WishItem(string Product, decimal MaxPrice);
