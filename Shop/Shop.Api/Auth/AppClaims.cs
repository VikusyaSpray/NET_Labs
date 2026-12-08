using Microsoft.IdentityModel.JsonWebTokens;

namespace Shop.Api.Auth;

public static class AppClaims
{
    public const string UserId = JwtRegisteredClaimNames.Sub;   // "sub"
    public const string Email = JwtRegisteredClaimNames.Email;  // "email"
    public const string Role = "role";
}
