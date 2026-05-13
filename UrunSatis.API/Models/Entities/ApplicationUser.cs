using Microsoft.AspNetCore.Identity;

namespace UrunSatis.API.Models.Entities;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}
