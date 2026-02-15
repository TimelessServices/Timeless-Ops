using TimelessOps.Domain.Entities;
using Microsoft.AspNetCore.Identity;
namespace TimelessOps.Domain.Identity;

public class ApplicationUser : IdentityUser
{
    // Optional but useful for UI
    public string? DisplayName { get; set; }

    // Nav (optional; convenient for queries)
    public ICollection<ClientUser> ClientUsers { get; set; } = [];
}