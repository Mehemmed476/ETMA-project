using Microsoft.AspNetCore.Identity;

namespace TaskManagementAPI.Domain.Entities;

public class AppUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = String.Empty;
    public string LastName { get; set; } = String.Empty;
}