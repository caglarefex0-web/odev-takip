using Microsoft.AspNetCore.Identity;

namespace OdevTakip.Api.Data;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}
