namespace Shop.Api.Dtos;

public record CustomerListItemDto(
    int Id,
    string FullName,
    string Phone,
    string DeliveryAddress,
    string? Email,
    int OrdersCount);
