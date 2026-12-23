using Microsoft.AspNetCore.Mvc;
using SmartKidsGuard.API.Error;

namespace SmartKidsGuard.API.Controllers
{
    [Route("Errors/")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorsController : ControllerBase
    {
        public ActionResult Error(int code)
        {
            if (code == 401)
            {
                return Unauthorized(new ApiResponse(401));
            }
            else if (code == 401)
            {
                return NotFound(new ApiResponse(404));
            }
            else
            {
                return StatusCode(code);
            }
        }
    }
}
