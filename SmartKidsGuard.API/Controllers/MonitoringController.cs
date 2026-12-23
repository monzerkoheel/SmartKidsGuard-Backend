using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Helper_Model.Monitoring;

namespace SmartKidsGuard.API.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    [ApiController]
    [Route("api/admin/monitoring")]
    [ApiExplorerSettings(GroupName = "admin")]
    public class MonitoringController : ControllerBase
    {
        private readonly IMonitoringService _monitoringService;

        public MonitoringController(IMonitoringService monitoringService)
        {
            _monitoringService = monitoringService;
        }

        [HttpGet("children-status")]
        public async Task<ActionResult<IReadOnlyList<ChildMonitoringModel>>> GetChildrenStatus()
            => Ok(await _monitoringService.GetChildrenStatusAsync());

        [HttpGet("critical")]
        public async Task<ActionResult<IReadOnlyList<ChildMonitoringModel>>> GetCritical()
            => Ok(await _monitoringService.GetCriticalAlertsAsync());

        [HttpGet("warnings")]
        public async Task<ActionResult<IReadOnlyList<ChildMonitoringModel>>> GetWarnings()
            => Ok(await _monitoringService.GetWarningsAsync());

        [HttpGet("devices")]
        public async Task<ActionResult<IReadOnlyList<DeviceMonitoringModel>>> GetDevices()
            => Ok(await _monitoringService.GetDevicesStatusAsync());

        [HttpGet("locations")]
        public async Task<ActionResult<IReadOnlyList<LocationMonitoringModel>>> GetLocations()
            => Ok(await _monitoringService.GetLastLocationsAsync());

        [HttpGet("last-child-location/{StudentId}")]
        public async Task<ActionResult<LastChildLocationMonitoringModel>> GetLastChildLocation(string StudentId)
        {
            return Ok(await _monitoringService.GetLastChildLocationAsync(StudentId));
        }
    }
}
