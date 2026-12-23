using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SmartKidsGuard.API.DTOs.Parent;
using SmartKidsGuard.API.Error;
using SmartKidsGuard.API.Helper;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using System.Security.Claims;

namespace SmartKidsGuard.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    [ApiExplorerSettings(GroupName = "parent")]
    public class ParentController : ControllerBase
    {
        private readonly IParentService _parentService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly UserManager<Parent> _userManager;
        private readonly IMapper _mapper;
        private readonly string _baseUrl;

        public ParentController(IParentService parentService, IWebHostEnvironment webHostEnvironment,UserManager<Parent> userManager, IConfiguration configuration, IMapper mapper)
        {
            _parentService = parentService;
            _webHostEnvironment = webHostEnvironment;
            _userManager = userManager;
            _mapper = mapper;
            _baseUrl = configuration["AppSettings:BaseUrl"]?? "";
        }

        [HttpPut("profile")]  // /api/Parent/profile
        [ProducesResponseType(typeof(ParentProfileDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<ParentProfileDto>> UpdateProfile(UpdateParentProfileDto model)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var parent = await _userManager.FindByIdAsync(parentId);
            if (parent == null)
                return NotFound(new ApiResponse(404));

            var result = await _parentService.EditParentDataAsync(Id: parentId, FullName: model.FullName, Email: model.Email, Address: model.Address, Relation: model.Relation, ImageUrl: null);
            
            return Ok(new ParentProfileDto
            {
                FullName = result.FullName,
                PhoneNumber = result.PhoneNumber,
                Email = result.Email,
                Address = result.Address,
                Relation = result.Relation,
                IsNotificationsEnabled = result.IsNotificationsEnabled,
                IsReportsEnabled = result.IsReportsEnabled,
            });
        }


        [HttpPut("upload-image")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<OperationResultModel>> UploadParentImage([FromForm] UploadeParentImageDto model)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var parent = await _userManager.FindByIdAsync(parentId);
            if (parent == null)
                return NotFound(new ApiResponse(404));

            var oldImageUrl = parent.ImageUrl;
            string newImageUrl = null;

            if (model.Image != null)
            {
                newImageUrl = await FileHandeler.SaveImageAsync(model.Image, _webHostEnvironment, ImageFolder.parents);
            }

            Parent result;

            try
            {
                result = await _parentService.EditParentDataAsync(Id:parentId,ImageUrl:newImageUrl,FullName:null,Email:null,Address:null,Relation:null);
            }
            catch
            {
                FileHandeler.DeleteImageIfExists(newImageUrl, _webHostEnvironment);
                throw;
            }

            if (!string.IsNullOrWhiteSpace(newImageUrl))
            {
                FileHandeler.DeleteImageIfExists(oldImageUrl, _webHostEnvironment);
            }
            var fullImageUrl = string.IsNullOrWhiteSpace(result.ImageUrl)
                               ? null
                               : $"{_baseUrl}{result.ImageUrl}";
            return Ok(new OperationResultModel
            {
                IsSuccess = true,
                Message = fullImageUrl
            });
        }


        [HttpGet("image")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> GetParentImage()
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var parent = await _userManager.FindByIdAsync(parentId);
            if (parent == null)
                return NotFound(new ApiResponse(404));

            var fullImageUrl = string.IsNullOrWhiteSpace(parent.ImageUrl)
                               ? null
                               : $"{_baseUrl}{parent.ImageUrl}";
            return Ok(new OperationResultModel
            {
                IsSuccess = true,
                Message = fullImageUrl
            });
        }

        [HttpGet("profile")]  // /api/Parent/profile
        [ProducesResponseType(typeof(ParentProfileDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<ParentProfileDto>> GetProfile()
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));

            var result = await _parentService.GetParentDataAsync(parentId);

            var fullImageUrl = string.IsNullOrWhiteSpace(result.ImageUrl)
                               ? null
                               : $"{_baseUrl}{result.ImageUrl}";
            return Ok(new ParentProfileDto
            {
                FullName = result.FullName,
                PhoneNumber = result.PhoneNumber,
                Email = result.Email,
                Address = result.Address,
                Relation = result.Relation,
                ImageUrl = fullImageUrl,
                IsNotificationsEnabled = result.IsNotificationsEnabled,
                IsReportsEnabled = result.IsReportsEnabled,
            });
        }

        [HttpPut("set-notifications")]  // /api/Parent/set-notifications
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> SetNotifications(SetNotificationsDto model)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));
            var result = await _parentService.SetNotificationsEnabledAsync(parentId, model.IsEnabled, model.DeviceToken);

            if (!result.IsSuccess)
                return BadRequest(new OperationResultModel
                {
                    IsSuccess = false,
                    Message = result.Message
                });

            return Ok(new OperationResultModel
            {
                IsSuccess = true,
                Message = result.Message
            });
        }

        [HttpPut("set-reports")]  // /api/Parent/set-reports
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> SetReports(SetReportsDto model)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));
            var result = await _parentService.SetReportsEnabledAsync(parentId, model.IsEnabled);

            if (!result.IsSuccess)
                return BadRequest(new OperationResultModel
                {
                    IsSuccess = false,
                    Message = result.Message
                });

            return Ok(new OperationResultModel
            {
                IsSuccess = true,
                Message = result.Message
            });
        }

        [HttpPut("delete-image")]  // /api/Parent/delete-image
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> DeleteImage()
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                return Unauthorized(new ApiResponse(401));
            var result = await _parentService.DeleteParentImageAsync(parentId);

            if (!result.IsSuccess)
                return BadRequest(new OperationResultModel
                {
                    IsSuccess = false,
                    Message = result.Message
                });
            if (result.IsSuccess) 
            { 
                FileHandeler.DeleteImageIfExists(result.Message,_webHostEnvironment);
            }
            return Ok(new OperationResultModel
            {
                IsSuccess = true,
                Message = "Image is deleted successfully"
            });
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("admin/parents")]
        [ApiExplorerSettings(GroupName = "admin")]
        public async Task<ActionResult<IReadOnlyList<ParentProfileDto>>> GetAllParents()
        {
            var result = await _parentService.GetAllParentsAsync();
            var perants = _mapper.Map<IReadOnlyList<ParentProfileDto>>(result, opt =>
            {
                opt.Items["BaseUrl"] = _baseUrl;
            });
            return Ok(perants);
        }

        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("admin/parents/{parentId}")]
        [ApiExplorerSettings(GroupName = "admin")]
        public async Task<ActionResult<ParentProfileDto>> GetParentById(string parentId)
        {
            var result = await _parentService.GetParentByIdAsync(parentId);
            var perant = _mapper.Map<ParentProfileDto>(result, opt =>
            {
                opt.Items["BaseUrl"] = _baseUrl;
            });
            return Ok(perant);
        }
    }
}
