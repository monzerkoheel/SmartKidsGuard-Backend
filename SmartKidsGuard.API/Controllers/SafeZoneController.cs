using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartKidsGuard.API.DTOs;
using SmartKidsGuard.API.DTOs.SafeZone;
using SmartKidsGuard.API.Error;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using System.Security.Claims;

namespace SmartKidsGuard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SafeZoneController : ControllerBase
    {
        private readonly ISafeZoneService _safeZoneService;
        private readonly IMapper _mapper;
        private readonly IChildService _childService;

        public SafeZoneController(ISafeZoneService safeZoneService,IMapper mapper,IChildService childService)
        {
            _safeZoneService = safeZoneService;
            _mapper = mapper;
            _childService = childService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(SafeZoneDto), StatusCodes.Status200OK)]
        [ApiExplorerSettings(GroupName = "parent")]
        public async Task<ActionResult<SafeZoneDto>> Create(CreateSafeZoneDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));
            
            var check = await _childService.CheckAuthorizationAsync(dto.ChildId, parentId);
            if (check == false)
                return StatusCode(403, new ApiResponse(403));
            
            var newSafeZone = _mapper.Map<CreateSafeZoneDto, SafeZone>(dto);
            var zone = await _safeZoneService.CreateAsync(newSafeZone);
            var result = _mapper.Map<SafeZone, SafeZoneDto>(zone);
            return Ok(result);
        }


        [HttpPut]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        [ApiExplorerSettings(GroupName = "parent")]
        public async Task<ActionResult<OperationResultModel>> Update(UpdateSafeZoneDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var check = await _safeZoneService.CheckSafeZoneAuthorizationAsync(dto.Id,parentId);
            if (check == false)
                return StatusCode(403, new ApiResponse(403));

            var result = await _safeZoneService.UpdateNameAsync(dto.Id, dto.Name);

            if (!result)
                return NotFound(new ApiResponse(404));

            return Ok(new OperationResultModel
            {
                IsSuccess = true,
                Message = "Safe Zone is updated successfully" 
            });
        }


        // Admin and SuperAdmin
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> Delete(int id)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");

            if (!isAdmin)
            {
                var check = await _safeZoneService.CheckSafeZoneAuthorizationAsync(id, parentId);
                if (check == false)
                    return StatusCode(403, new ApiResponse(403));
            }

            var result = await _safeZoneService.DeleteAsync(id);

            if (!result)
                return NotFound(new ApiResponse(404));

            return Ok(new OperationResultModel
            {
                IsSuccess = true,
                Message = "Safe Zone is deleted successfully"
            });
        }


        // Admin and SuperAdmin
        [HttpGet("child/{childId}")]
        [ProducesResponseType(typeof(SafeZoneDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<SafeZoneDto>>> GetChildZones(int childId)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");

            if (!isAdmin)
            {
                var check = await _childService.CheckAuthorizationAsync(childId, parentId);
                if (check == false)
                    return StatusCode(403, new ApiResponse(403));
            }

            var zones = await _safeZoneService.GetChildZonesAsync(childId);

            var result = _mapper.Map<IReadOnlyList<SafeZone>, IReadOnlyList<SafeZoneDto>>(zones);

            return Ok(result);
        }


        // Admin and SuperAdmin
        [HttpGet("home-safezone/{childId}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> CheckChildHome(int childId)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");

            if (!isAdmin)
            {
                var check = await _childService.CheckAuthorizationAsync(childId, parentId);
                if (check == false)
                    return StatusCode(403, new ApiResponse(403));
            }

            var result = await _safeZoneService.HaveHomeSafeZoneAsync(childId);

            return Ok(result);
        }


        // Admin and SuperAdmin
        [HttpGet("school-safezone/{childId}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> CheckChildSchool(int childId)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");

            if (!isAdmin)
            {
                var check = await _childService.CheckAuthorizationAsync(childId, parentId);
                if (check == false)
                    return StatusCode(403, new ApiResponse(403));
            }

            var result = await _safeZoneService.HaveSchoolSafeZoneAsync(childId);

            return Ok(result);
        }


        // Admin and SuperAdmin
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SafeZoneDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SafeZoneDto>> GetById(int id)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");

            if (!isAdmin)
            {
                var check = await _safeZoneService.CheckSafeZoneAuthorizationAsync(id, parentId);
                if (check == false)
                    return StatusCode(403, new ApiResponse(403));
            }

            var zone = await _safeZoneService.GetByIdAsync(id);

            if (zone == null)
                return NotFound();

            var result = _mapper.Map<SafeZone, SafeZoneDto>(zone);
            return Ok(result);
        }
    }
}
