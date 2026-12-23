using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SmartKidsGuard.API.DTOs.Location;
using SmartKidsGuard.API.Error;
using SmartKidsGuard.API.Hubs;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;

namespace SmartKidsGuard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "parent")]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _locationService;
        private readonly IDeviceService _deviceService;
        private readonly IHubContext<LocationHub> _hubContext;
        private readonly IConfiguration _configuration;

        public LocationController(ILocationService locationService,IDeviceService deviceService, IHubContext<LocationHub> hubContext , IConfiguration configuration)
        {
            _locationService = locationService;
            _deviceService = deviceService;
            _hubContext = hubContext;
            _configuration = configuration;
        }


        [HttpPost]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> ReceiveLocation([FromBody] NewLocationDto location)
        {
            var apiKey = Request.Headers["X-API-KEY"].FirstOrDefault();
            var config = _configuration["HardwareSecurity:BraceletKey"];
            if (string.IsNullOrEmpty(apiKey) || !apiKey.Equals(config))
                return Unauthorized(new ApiResponse(401));

            if (!ModelState.IsValid)
            return BadRequest(new ApiResponse(400));

            var deviceId = await _locationService.CheckDeviceInfoAsync(location.DeviceIdentifier);
            var time = DateTime.UtcNow;
            var result = await _locationService.SaveLocationAsync(new DeviceLocation
            {
                DeviceId = deviceId,
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                BatteryLevel = location.BatteryLevel,
                Timestamp = time
            });

            if (result is null)
                return BadRequest(new ApiResponse(400));
            var device = await _deviceService.GetDeviceAsync(deviceId);
            var childId = device.ChildId.Value;
            try
            {
                await _locationService.CheckBatteryLevelAsync(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            await _hubContext.Clients.Group(childId.ToString()).SendAsync("ReceiveLocation", new
            {
                latitude = location.Latitude,
                longitude = location.Longitude,
                batteryLevel = location.BatteryLevel,
                timestamp = time
            });
            return Ok(new OperationResultModel { IsSuccess = true });
        }

        [HttpPost("bracelet-status")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> UpdateBraceletStatus([FromBody] BraceletStatusDto dto)
        {
            var apiKey = Request.Headers["X-API-KEY"].FirstOrDefault();
            var config = _configuration["HardwareSecurity:BraceletKey"];
            if (string.IsNullOrEmpty(apiKey) || !apiKey.Equals(config))
                return Unauthorized(new ApiResponse(401));

            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse(400));

            var result = await _locationService.HandleBraceletStatusAsync(dto.DeviceIdentifier , dto.IsWorn);

            if (!result)
                return BadRequest(new ApiResponse(400, "No change in bracelet state"));

            return Ok(new OperationResultModel { IsSuccess = true });
        }
    }
}
