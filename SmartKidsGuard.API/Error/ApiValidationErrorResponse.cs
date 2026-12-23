namespace SmartKidsGuard.API.Error
{
    public class ApiValidationErrorResponse : ApiResponse
    {
        public ICollection<string> Errors { get; set; }
        public ApiValidationErrorResponse() : base(400)
        {
            Errors = new List<string>();
        }
    }
}
