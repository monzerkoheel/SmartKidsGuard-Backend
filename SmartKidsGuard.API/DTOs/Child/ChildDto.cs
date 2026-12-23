namespace SmartKidsGuard.API.DTOs.Child
{
    public class ChildDto
    {
        public int Id { get; set; }
        public string? StudentId { get; set; }
        public string? FullName { get; set; }
        public int? Age { get; set; }
        public DateOnly? BirthDate { get; set; }
        public string? Grade { get; set; }
        public string? ImageUrl { get; set; }
        public string? School { get; set; }
    }
}
