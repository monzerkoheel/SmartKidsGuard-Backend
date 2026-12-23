using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartKidsGuard.API.DTOs;
using SmartKidsGuard.API.DTOs.Device;
using SmartKidsGuard.API.Error;
using SmartKidsGuard.API.Helper;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Contracts.Specifications.Device_Specifications;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace SmartKidsGuard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class DeviceController : ControllerBase
    {
        private readonly IDeviceService _deviceService;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ISchoolService _schoolService;
        private readonly IConfiguration _configuration;

        public DeviceController(IDeviceService deviceService, IMapper mapper,IWebHostEnvironment webHostEnvironment,ISchoolService schoolService, IConfiguration configuration)
        {
            _deviceService = deviceService;
            _mapper = mapper;
            _webHostEnvironment = webHostEnvironment;
            _schoolService = schoolService;
            _configuration = configuration;
        }

        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost("create-device")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> CreateSingleDevice(CreateDeviceDto model)
        {
            var device = new Device
            {
                SerialNumber = model.SerialNumber,
                DeviceIdentifier = model.Identifier
            };
            var result = await _deviceService.AddSingleDeviceAsync(device);
            if (!result.IsSuccess)
                return BadRequest(new OperationResultModel
                {
                    IsSuccess = false,
                    Message = result.Message
                });

            return Ok(result);
        }

        
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost("add-bulk")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<OperationResultModel>> UploadDevices([FromForm] UploadDevicesDto dto)
        {
            var sheet = dto.Sheet;
            if (sheet == null)
            {
                return BadRequest(new ApiValidationErrorResponse
                {
                    Errors = new[] { "No file uploaded." }
                });
            }

            if (sheet.Length == 0)
            {
                return BadRequest(new ApiValidationErrorResponse
                {
                    Errors = new[] { "File is empty." }
                });
            }
            var allowedExtensions = new[] { ".csv", ".xlsx" };
            var extension = Path.GetExtension(sheet.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest(new ApiValidationErrorResponse
                {
                    Errors = new[] { "Unsupported file format. Only .csv and .xlsx are allowed." }
                });
            }

            List<Device> devices;

            using var stream = sheet.OpenReadStream();

            if (extension == ".csv")
            {
                devices = FileHandeler.DevicesParseCsv(stream);
            }
            else
            {
                devices = FileHandeler.DevicesParseExcel(stream);
            }

            var result = await _deviceService.AddMultiDeviceAsync(devices);

            if (!result.IsSuccess)
                return BadRequest(new ApiValidationErrorResponse
                {
                    Errors = new[] { result.Message }
                });

            return Ok(result);
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet]
        [ProducesResponseType(typeof(PaginationModel<DeviceDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PaginationModel<DeviceDto>>> GetDevices([FromQuery] DeviceSpecParams specParams)
        {
            var devices = await _deviceService.GetDevicesAsync(specParams);
            var data = _mapper.Map<IReadOnlyList<DeviceDto>>(devices.Data);

            var result = new PaginationModel<DeviceDto>
            (
                devices.PageIndex,
                devices.PageSize,
                devices.TotalCount,
                data
            );
            return Ok(result);
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(DeviceDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<DeviceDto>> GetDevice(int id)
        {
            var device = await _deviceService.GetDeviceAsync(id);
            if (device == null)
            {
                return NotFound(new ApiResponse(404));
            }
            var result = _mapper.Map<DeviceDto>(device);
            return Ok(result);
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPut("status/{id}")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> UpdateStatus(int id, [FromBody] UpdateDeviceStatusDto model)
        {
            var result = await _deviceService.UpdateStatusAsync(id, model.status);
            if (result == null)
            {
                return NotFound(new ApiResponse(404));
            }
            if(result.IsSuccess == false)
            {
                return BadRequest(new ApiResponse(400));
            }
            return Ok(new OperationResultModel { IsSuccess = result.IsSuccess,Message = result.Message});
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPut("school-pair")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> PairToSchool([FromBody] PairToSchoolDto model)
        {
            var school = await _schoolService.GetByIdAsync(model.SchoolId);
            var devices = await _deviceService.SchoolPairAsync(model.SchoolId, model.Count);
            if (devices == null)
            {
                return Ok(new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "There aren't enough devices."
                });
            }
            var excelSheet = FileHandeler.GenerateDevicesWorkbook(devices);
            var schoolName = Regex.Replace(school.Name, @"\s+", "_");
            var bytes = new byte[3];
            RandomNumberGenerator.Fill(bytes);
            var chars = bytes.Select(b => (char)('A' + (b % 26))).ToArray();
            var id = new string(chars);
            var fileName = $"{schoolName}_devices_{DateTime.UtcNow:yyyyMMdd}_{id}.xlsx";
            var sheetUrl = FileHandeler.SaveExcelFile(excelSheet, _webHostEnvironment, fileName);
            await _deviceService.SaveFileAsync(fileName, sheetUrl, model.SchoolId);
            var fullSheetUrl = FileHandeler.GetFullUrl(_configuration, sheetUrl);
            return Ok(new OperationResultModel
            {
                IsSuccess = true,
                Message = $"Devices are paired successfully.\nYou can download it from {fullSheetUrl}"
            });
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPut("unpair-school/{deviceId}")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> UnpairFromSchool(int deviceId)
        {
            var result = await _deviceService.UnpairFromSchoolAsync(deviceId);

            if (result == null)
                return NotFound(new ApiResponse(404));

            if (!result.IsSuccess)
            {
                return BadRequest(new ApiValidationErrorResponse
                {
                    Errors = new[] { result.Message }
                });
            }

            return Ok(new OperationResultModel
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message
            });
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("school-devices-files")]
        [ProducesResponseType(typeof(IReadOnlyList<SchoolDevicesFileDto?>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<SchoolDevicesFileDto?>>> GetAll()
        {
            var files = await _deviceService.GetAllFilesAsync();
            var result = new List<SchoolDevicesFileDto>();
            foreach (var file in files) 
            {
                var school = await _schoolService.GetByIdAsync(file.SchoolId);
                result.Add(new SchoolDevicesFileDto
                {
                    Id = file.Id,
                    FileName = file.FileName,
                    CreatedAt = file.CreatedAt,
                    FilePath = FileHandeler.GetFullUrl(_configuration, file.FilePath),
                    School = school.Name
                });
            }
            return Ok(result);
        }









        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("unpair-child/{deviceId}")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> UnpairChild(int deviceId)
        {
            var result = await _deviceService.UnpairChildAsync(deviceId);

            if (!result.IsSuccess)
            {
                return BadRequest(new ApiValidationErrorResponse
                {
                    Errors = new[] { result.Message }
                });
            }

            return Ok(new OperationResultModel
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message
            });
        }



        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("full-devices")]
        [ProducesResponseType(typeof(PaginationModel<Device>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PaginationModel<Device>>> GetFullDevices([FromQuery] DeviceSpecParams specParams)
        {
            var devices = await _deviceService.GetDevicesAsync(specParams);
            return Ok(devices);
        }


        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> DeleteDevice(int id)
        {
            var result = await _deviceService.DeleteAsync(id);
            if (result == null)
            {
                return NotFound(new ApiResponse(404));
            }
            if (!result.IsSuccess)
            {
                return BadRequest(new ApiValidationErrorResponse
                {
                    Errors = new[] { result.Message }
                });
            }
            return Ok(new OperationResultModel { IsSuccess = result.IsSuccess, Message = result.Message });
        }

    }
}
