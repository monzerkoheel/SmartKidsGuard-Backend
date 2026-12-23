namespace SmartKidsGuard.API.Error
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public ApiResponse(int SD, string? M = null)
        {
            StatusCode = SD;
            if (M != null)
            { Message = M; }
            else { Message = GetDefaultMessageForStatusCode(SD); }
        }
        private string? GetDefaultMessageForStatusCode(int statusCode)
        {
            return statusCode switch
            {
                400 => "Bad Request",
                401 => "UnAuthorized",
                403 => "Forbidded",
                404 => "Not Found",
                500 => "Server Error",
                _ => null
            };
        }
    }
}
