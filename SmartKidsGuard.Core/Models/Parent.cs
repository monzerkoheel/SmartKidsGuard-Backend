using Microsoft.AspNetCore.Identity;

namespace SmartKidsGuard.Core.Models
{
    public class Parent : IdentityUser
    {
        public string FullName { get; set; }
        public string? ImageUrl { get; set; }
        public string? Address { get; set; }
        public string? Relation {  get; set; }
        public bool IsNotificationsEnabled { get; set; } = false;
        public bool IsReportsEnabled { get; set; } = false;
        public string? DeviceToken { get; set; }
        public virtual ICollection<ParentChild> Children { get; set; } = new HashSet<ParentChild>();
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new HashSet<RefreshToken>();
    }
}
