using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartKidsGuard.API.DTOs;
using SmartKidsGuard.API.DTOs.Child;
using SmartKidsGuard.API.Error;
using SmartKidsGuard.API.Helper;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Contracts.Specifications.Child_Specifications;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using System.Security.Claims;

namespace SmartKidsGuard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChildController : ControllerBase
    {
        private readonly IChildService _childService;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public ChildController(IChildService childService, IWebHostEnvironment environment, IConfiguration configuration,IMapper mapper)
        {
            _childService = childService;
            _environment = environment;
            _configuration = configuration;
            _mapper = mapper;
        }

        [HttpPost("create-child")]
        [Authorize]
        [ProducesResponseType(typeof(ChildDto), StatusCodes.Status200OK)]
        [ApiExplorerSettings(GroupName = "parent")]
        public async Task<ActionResult<ChildDto>> CreateChild(CreateChildDto model)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var fullName = $"{model.FirstName} {model.LastName}";
            var functioonResult = await _childService.AddChildAsync(parentId,fullName,model.Age,model.SchoolId,model.SecurityKey);
            var result = _mapper.Map<ChildDto>(functioonResult, opt =>
            {
                opt.Items["BaseUrl"] = $"{_configuration["AppSettings:BaseUrl"]}";
            });
            return Ok(result);
        }


        [HttpPut("update-child-data")]
        [Authorize]
        [ProducesResponseType(typeof(ChildDto), StatusCodes.Status200OK)]
        [ApiExplorerSettings(GroupName = "parent")]
        public async Task<ActionResult<ChildDto>> UpdateChild(UpdateChildDto model)
        {
            if (model.FullName == null &&
                model.Age == null &&
                model.BirthDate == null &&
                model.Grade == null)
            {
                return BadRequest("No data to update");
            }
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized();
            var check = await _childService.CheckAuthorizationAsync(model.ChildId, parentId);
            if (check == false)
                return StatusCode(403, new ApiResponse(403));
            var child = await _childService.GetChildByIdAsync(model.ChildId);

            var functioonResult = await _childService.UpdateChildAsync(ChildId:child.Id, FullName: model.FullName,Age:model.Age,BirthDate:model.BirthDate,Grade:model.Grade);
            var result = _mapper.Map<ChildDto>(functioonResult, opt =>
            {
                opt.Items["BaseUrl"] = $"{_configuration["AppSettings:BaseUrl"]}";
            });
            return Ok(result);
        }


        [HttpPut("upload-image")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        [Consumes("multipart/form-data")]
        [ApiExplorerSettings(GroupName = "parent")]
        public async Task<ActionResult<OperationResultModel>> UploadChildImage([FromForm] UploadChildImageDto model)
        {
            if (model.Image == null)
                return BadRequest(new ApiResponse(400));

            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var check = await _childService.CheckAuthorizationAsync(model.ChildId, parentId);
            if (check == false)
                return StatusCode(403, new ApiResponse(403));

            var child = await _childService.GetChildByIdAsync(model.ChildId);
            var oldImageUrl = child.ImageUrl;
            string newImageUrl = null;

            if (model.Image != null)
            {
                newImageUrl = await FileHandeler.SaveImageAsync(model.Image, _environment, ImageFolder.children);
            }

            var result = await _childService.UploadChildImageAsync(child.Id, newImageUrl);
            
            if (!string.IsNullOrWhiteSpace(newImageUrl))
            {
                FileHandeler.DeleteImageIfExists(oldImageUrl, _environment);
            }
            var fullImageUrl = string.IsNullOrWhiteSpace(result.Message)
                               ? null
                               : $"{_configuration["AppSettings:BaseUrl"]}{result.Message}";
            return Ok(new OperationResultModel
            {
                IsSuccess = result.IsSuccess,
                Message = fullImageUrl
            });
        }


        [HttpGet("image/{childId}")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        [ApiExplorerSettings(GroupName = "parent")]
        public async Task<ActionResult<OperationResultModel>> GetChildImage(int childId)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));
            var check = await _childService.CheckAuthorizationAsync(childId, parentId);
            if (check == false)
                return StatusCode(403, new ApiResponse(403));
            var result = await _childService.GetChildImageAsync(childId);
            var fullImageUrl = string.IsNullOrWhiteSpace(result.Message)
                                ? null
                                : $"{_configuration["AppSettings:BaseUrl"]}{result.Message}";
            return Ok(new OperationResultModel
            {
                IsSuccess = result.IsSuccess,
                Message = fullImageUrl
            });
        }


        [HttpDelete("delete-child-image/{childId}")]
        [Authorize]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        [ApiExplorerSettings(GroupName = "parent")]
        public async Task<ActionResult<OperationResultModel>> DeleteImage(int childId)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));
            var child = await _childService.GetChildByIdAsync(childId);
            if(child == null)
            {
                return NotFound(new ApiResponse(404));
            }
            var check = await _childService.CheckAuthorizationAsync(childId, parentId);
            if (check == false)
                return StatusCode(403, new ApiResponse(403));
            var imageUrl = child.ImageUrl;

            var result = await _childService.DeleteChildImageAsync(childId);

            if (!result)
                return BadRequest(new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Server Error"
                });
            if (result)
            {
                FileHandeler.DeleteImageIfExists(imageUrl, _environment);
            }
            return Ok(new OperationResultModel
            {
                IsSuccess = true,
                Message = "Image is deleted successfully"
            });
        }


        [Authorize]
        [HttpPost("pair-child")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        [ApiExplorerSettings(GroupName = "parent")]
        public async Task<ActionResult<OperationResultModel>> PairChild(PairChildDto dto) 
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));
            var result = await _childService.PairChildAsync(dto.studentId, dto.securityKey, parentId);
            return Ok(result);
        }


        [Authorize]
        [HttpGet("my-children")]
        [ProducesResponseType(typeof(ChildDto), StatusCodes.Status200OK)]
        [ApiExplorerSettings(GroupName = "parent")]
        public async Task<ActionResult<IReadOnlyList<ChildDto>>> GetParentChildren()
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var functioonResult = await _childService.GetParentChildrenAsync(parentId);
            var result = _mapper.Map<IReadOnlyList<ChildDto>>(functioonResult, opt =>
            {
                opt.Items["BaseUrl"] = $"{_configuration["AppSettings:BaseUrl"]}";
            });
            return Ok(result);
        }


        [Authorize]
        [HttpGet("home-page-children")]
        [ProducesResponseType(typeof(FullChildInformationsDto), StatusCodes.Status200OK)]
        [ApiExplorerSettings(GroupName = "parent")]
        public async Task<ActionResult<IReadOnlyList<FullChildInformationsDto>>> GetParentChildrenInformations()
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var children = await _childService.GetParentFullChildrenAsync(parentId);
            var result = _mapper.Map<IReadOnlyList<FullChildInformationsDto>>(children, opt =>
            {
                opt.Items["BaseUrl"] = $"{_configuration["AppSettings:BaseUrl"]}";
            });
            return Ok(result);
        }


        [Authorize]
        [HttpGet("{childId}")]
        [ProducesResponseType(typeof(ChildDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<ChildDto>> GetChildById(int childId)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));
            var functioonResult = await _childService.GetChildByIdAsync(childId);
            var check = await _childService.CheckAuthorizationAsync(childId, parentId);
            if (check == false)
                return StatusCode(403, new ApiResponse(403));
            var result = _mapper.Map<ChildDto>(functioonResult, opt =>
            {
                opt.Items["BaseUrl"] = $"{_configuration["AppSettings:BaseUrl"]}";
            });
            return Ok(result);
        }


        [Authorize]
        [HttpGet("school-admins/{childId}")]
        [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
        [ApiExplorerSettings(GroupName = "parent")]
        public async Task<ActionResult<IReadOnlyList<string>>> GetSchoolAdminsPhones(int childId)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));
            var school = await _childService.GetSchoolAdminsPhonesByChildIdAsync(childId);
            var check = await _childService.CheckAuthorizationAsync(childId, parentId);
            if (check == false)
                return StatusCode(403, new ApiResponse(403));
            return Ok(new SchoolAdminsPhonesDto
            {
                SchoolAdministrationPhoneNumber = school.SchoolAdministrationPhoneNumber,
                SupervisorBusPhoneNumber = school.SupervisorBusPhoneNumber,
                SchoolSecurityPhoneNumber = school.SchoolSecurityPhoneNumber
            });
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("student/{studentId}")]
        [ProducesResponseType(typeof(ChildDto), StatusCodes.Status200OK)]
        [ApiExplorerSettings(GroupName = "admin")]
        public async Task<ActionResult<ChildDto>> GetChildByStudentId(string studentId)
        {
            var functioonResult = await _childService.GetChildByStudentIdAsync(studentId);
            var result = _mapper.Map<ChildDto>(functioonResult, opt =>
            {
                opt.Items["BaseUrl"] = $"{_configuration["AppSettings:BaseUrl"]}";
            });
            return Ok(result);
        }


        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("delete-child/{childId}")]
        [ApiExplorerSettings(GroupName = "admin")]
        public async Task<ActionResult> DeleteChild(int childId)
        {
            var isDeleted = await _childService.DeleteChildAsync(childId);

            if (!isDeleted)
                return NotFound("Child not found or deletion failed");

            return Ok("Child deleted successfully");
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPut("unpair-parent")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        [ApiExplorerSettings(GroupName = "admin")]
        public async Task<ActionResult<OperationResultModel>> UnpairParent(UnpairParentChildDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _childService.UnpairParentAsync(dto.ParentId, dto.ChildId);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);

        }


        [Authorize]
        [HttpGet("child-notifications/{childId}")]
        [ProducesResponseType(typeof(NotificationDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<NotificationDto>>> GetChildNotifications(int childId)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var isAdmin = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");

            if (!isAdmin)
            {
                var check = await _childService.CheckAuthorizationAsync(childId, parentId);
                if (!check)
                    return StatusCode(403, new ApiResponse(403));
            }
            

            var result = await _childService.GetChildNotificationsAsync(childId);
            var notifications = _mapper.Map<IReadOnlyList<Notification>, IReadOnlyList<NotificationDto>>(result);
            return Ok(notifications);
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("by-admin")]
        [ApiExplorerSettings(GroupName = "admin")]
        public async Task<ActionResult<PaginationModel<ChildDto>>> GetAllChildren([FromQuery] ChildSpecParams specParams)
        {
            var functioonResult = await _childService.GetAllChildrenAsync(specParams);
            var result = _mapper.Map<PaginationModel<ChildDto>>(functioonResult, opt =>
            {
                opt.Items["BaseUrl"] = $"{_configuration["AppSettings:BaseUrl"]}";
            });
            return Ok(result);
        }

        /*[Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("by-school/{schoolId}")]
        [ApiExplorerSettings(GroupName = "admin")]
        public async Task<ActionResult<IReadOnlyList<ChildResponse>>> GetChildrenBySchool(int schoolId)
        {
            var result = await _childService.GetChildrenBySchoolAsync(schoolId);
            return Ok(result);
        }*/


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("unlinked")]
        [ApiExplorerSettings(GroupName = "admin")]
        public async Task<ActionResult<IReadOnlyList<ChildDto>>> GetChildrenWithoutParent()
        {
            var functioonResult = await _childService.GetChildrenWithoutParentAsync();
            var result = _mapper.Map<ChildDto>(functioonResult, opt =>
            {
                opt.Items["BaseUrl"] = $"{_configuration["AppSettings:BaseUrl"]}";
            });
            return Ok(result);
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("child-status-student/{childStudId}")]
        [ApiExplorerSettings(GroupName = "admin")]
        public async Task<ActionResult<ChildStatusDto>> GetChildStatusByStudentId(string childStudId)
        {
            var result = await _childService.GetChildStatusByStudentIdAsync(childStudId);
            var x = _mapper.Map<ChildStatusDto>(result);
            return Ok(x);
        }

        [Authorize]
        [HttpGet("child-status-child/{childId}")]
        public async Task<ActionResult<ChildStatusDto>> GetChildStatusByChildId(int childId)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));
            var check = await _childService.CheckAuthorizationAsync(childId, parentId);
            if (check == false)
                return StatusCode(403, new ApiResponse(403));

            var result = await _childService.GetChildStatusByChildIdAsync(childId);
            var x = _mapper.Map<ChildStatusDto>(result);
            return Ok(x);
        }
    }
}
