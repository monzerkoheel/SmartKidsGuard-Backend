namespace SmartKidsGuard.API.DTOs.Child
{
    public class UploadChildImageDto
    {
        public int ChildId { get; set; }
        public IFormFile Image { get; set; }
    }
}
