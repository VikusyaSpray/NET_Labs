using System.ComponentModel.DataAnnotations;

namespace Shop.Api.Dtos;

public record UserListItemDto(int Id, string Email, string Role, bool IsActive, DateTime CreatedAt);

public record ChangeRoleDto(
    [Required, RegularExpression("^(Admin|Staff|Customer)$", ErrorMessage = "Роль: Admin, Staff або Customer")] string Role);
