namespace SmartKidsGuard.API.DTOs.Child
{
    public enum ChildState
    {
        Normal,
        Warning,
        Offline
    }
    public class FullChildInformationsDto
    {
        public int ChildId { get; set; }
        public string FullName { get; set; }
        public string SchoolName { get; set; }
        public string StudentId { get; set; }
        public string? Grade { get; set; }
        public string? ImageUrl { get; set; }
        public ChildState ChildState { get; set; }
        public string SchoolAdministrationPhoneNumber { get; set; }
        public string SupervisorBusPhoneNumber { get; set; }
        public string SchoolSecurityPhoneNumber { get; set; }
    }
}
