namespace Shop.Api.Errors;

public class NotFoundException : Exception
{
    public NotFoundException(string entityName, object key)
        : base($"{entityName} з id {key} не знайдено")
    {
    }

    public NotFoundException(string message)
        : base(message)
    {
    }
}

public class ConflictException : Exception
{
    public ConflictException(string message)
        : base(message)
    {
    }
}

// Знадобиться для правил предметної області в ПР №8
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message)
        : base(message)
    {
    }
}
