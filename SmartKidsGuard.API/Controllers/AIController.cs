using Microsoft.AspNetCore.Mvc;
using SmartKidsGuard.API.Error;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Helper_Model;

namespace SmartKidsGuard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class AIController : ControllerBase
    {
        private readonly IAIService _aiService;
        private readonly IConfiguration _configuration;

        public AIController(IAIService aiService, IConfiguration configuration)
        {
            _aiService = aiService;
            _configuration = configuration;
        }

        [HttpPost("ai-response")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]

        public async Task<ActionResult<bool>> ReceiveAIResult(AIResponseModel model)
        {
            var apiKey = Request.Headers["X-AI-KEY"].FirstOrDefault();
            var config = _configuration["AISettings:ApiKey"];
            if (string.IsNullOrEmpty(apiKey) || !apiKey.Equals(config))
                return Unauthorized(new ApiResponse(401));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _aiService.ProcessAIResultAsync(model);

            return Ok(result);
        }
    }
}
