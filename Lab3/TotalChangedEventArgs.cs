using System;

namespace Lab3;

/// <summary>
/// Клас аргументів події зміни підсумкової суми кошика за стандартним шаблоном .NET.
/// Містить стару та нову суму до сплати.
/// </summary>
public class TotalChangedEventArgs : EventArgs
{
    /// <summary>
    /// Попередня сума кошика до зміни (грн)
    /// </summary>
    public decimal OldTotal { get; }

    /// <summary>
    /// Нова сума кошика після зміни з урахуванням знижки (грн)
    /// </summary>
    public decimal NewTotal { get; }

    public TotalChangedEventArgs(decimal oldTotal, decimal newTotal)
    {
        OldTotal = oldTotal;
        NewTotal = newTotal;
    }
}
