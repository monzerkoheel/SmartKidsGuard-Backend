namespace SmartKidsGuard.API.DTOs.Child
{
    public class CreateChildDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public int SchoolId { get; set; }
        public string SecurityKey { get; set; }
    }
}
