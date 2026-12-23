namespace SmartKidsGuard.API.DTOs.Child
{
    public class UpdateChildDto
    {
        public int ChildId { get; set; }
        public string? FullName { get; set; }
        public int? Age { get; set; }
        public DateOnly? BirthDate { get; set; }
        public string? Grade { get; set; }
    }
}
