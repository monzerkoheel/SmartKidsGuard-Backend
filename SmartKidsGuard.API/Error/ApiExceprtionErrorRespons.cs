namespace SmartKidsGuard.API.Error
{
    public class ApiExceprtionErrorRespons : ApiResponse
    {
        public string? Detsils { get; set; }
        public ApiExceprtionErrorRespons(int SD, string? M = null, string? D = null) : base(SD, M)
        {
            D = Detsils;
        }

    }
}
