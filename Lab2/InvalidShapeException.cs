using System;

namespace Lab2;

/// <summary>
/// Користувацький клас винятку для некоректних параметрів геометричних фігур.
/// Містить 3 стандартні конструктори згідно з рекомендаціями Microsoft.
/// </summary>
public class InvalidShapeException : Exception
{
    public InvalidShapeException() 
        : base("Помилка: вказано неприпустимі геометричні параметри фігури.") 
    { 
    }

    public InvalidShapeException(string message) 
        : base(message) 
    { 
    }

    public InvalidShapeException(string message, Exception inner) 
        : base(message, inner) 
    { 
    }
}
