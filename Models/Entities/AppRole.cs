using Microsoft.AspNetCore.Identity;

namespace ElearningMvc.Models.Entities;

public class AppRole : IdentityRole
{
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public AppRole() : base() { }
    public AppRole(string roleName, string? description = null) : base(roleName)
    {
        Description = description;
    }
}
