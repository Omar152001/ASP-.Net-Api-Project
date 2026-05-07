using Microsoft.AspNetCore.Identity;

namespace first.models.context
{
    public class AppUser : IdentityUser
    {
        public string Address { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
    }
}
