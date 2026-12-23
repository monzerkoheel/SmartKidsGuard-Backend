namespace SmartKidsGuard.API.DTOs.Parent
{
    public class ParentProfileDto
    {
        public string? Id { get; set; }
        public string FullName { get; set; }
        public string? Email { get; set; }
        public string PhoneNumber { get; set; }
        public string? ImageUrl { get; set; }
        public string? Address { get; set; }
        public string? Relation { get; set; }
        public bool IsNotificationsEnabled { get; set; }
        public bool IsReportsEnabled { get; set; }
    }
}
