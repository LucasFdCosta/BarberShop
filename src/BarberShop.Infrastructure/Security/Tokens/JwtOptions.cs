using System.ComponentModel.DataAnnotations;

namespace BarberShop.Infrastructure.Security.Tokens;

public sealed class JwtOptions
{
    public const string SectionName = "Settings:Jwt";

    [Required(AllowEmptyStrings = false)]
    public string SigningKey { get; init; } = string.Empty;

    [Range(typeof(uint), "1", "4294967295")]
    public uint TokenValidityInMinutes { get; init; }
}
