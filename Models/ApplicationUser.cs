using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }   // KHÔNG [Required]
    public string? Address { get; set; }
    public string? Age { get; set; }
}
