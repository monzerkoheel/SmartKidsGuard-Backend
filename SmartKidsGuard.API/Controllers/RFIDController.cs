using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartKidsGuard.API.DTOs.Device;
using SmartKidsGuard.API.Error;
using SmartKidsGuard.Core.Service_Response_Model;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.API.Helper;
using SmartKidsGuard.Core.Contracts.Specifications.Readers_Specifications;
using AutoMapper;
using System.Text.RegularExpressions;
using SmartKidsGuard.API.DTOs.RFID;
using System.Security.Cryptography;

namespace SmartKidsGuard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "admin")]
    public class RFIDController : ControllerBase
    {
        private readonly IRFIDService _RFIDService;
        private readonly IMapper _mapper;
        private readonly ISchoolService _schoolService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public RFIDController(IRFIDService RFIDService, IMapper mapper,ISchoolService schoolService, IWebHostEnvironment env,IConfiguration configuration)
        {
            _RFIDService = RFIDService;
            _mapper = mapper;
            _schoolService = schoolService;
            _env = env;
            _configuration = configuration;
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost("create-reader")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> CreateSingleReader(CreateDeviceDto model)
        {
            var reder = new RFIDReader
            {
                ReaderIdentifier = model.Identifier,
                SerialNumber = model.SerialNumber,
            };
            var result = await _RFIDService.AddSingleReaderAsync(reder);

            return Ok(result);
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost("add-readers-bulk")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> UploadReaders([FromForm] UploadDevicesDto dto)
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

            List<RFIDReader> readers;

            using var stream = sheet.OpenReadStream();

            if (extension == ".csv")
            {
                readers = FileHandeler.ReadersParseCsv(stream);
            }
            else
            {
                readers = FileHandeler.ReadersParseExcel(stream);
            }

            var result = await _RFIDService.AddMultiReadersAsync(readers);

            return Ok(result);
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]

        public async Task<ActionResult<IReadOnlyList<RFIDReaderDto>>> GetReaders([FromQuery] ReaderSpecParams specParams)
        {
            var readers = await _RFIDService.GetReadersAsync(specParams);
            var result = _mapper.Map<IReadOnlyList<RFIDReaderDto>>(readers);
            return Ok(result);
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(RFIDReaderDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<RFIDReaderDto>> GetReader(int id)
        {
            var reader = await _RFIDService.GetReaderAsync(id);
            var result = _mapper.Map<RFIDReaderDto>(reader);
            return Ok(result);
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPut("school-pair")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> PairToSchool([FromBody] PairRFIDReadersToSchoolDto model)
        {
            var school = await _schoolService.GetByIdAsync(model.SchoolId);
            var readers = await _RFIDService.SchoolPairAsync(model.SchoolId, model.GateReadersCount,model.BusReadersCount);

            var excelSheet = FileHandeler.GenerateReadersWorkbook(readers);
            var schoolName = Regex.Replace(school.Name, @"\s+", "_");
            var bytes = new byte[3];
            RandomNumberGenerator.Fill(bytes);
            var chars = bytes.Select(b => (char)('A' + (b % 26))).ToArray();
            var id = new string(chars);
            var fileName = $"{schoolName}_readers_{DateTime.UtcNow:yyyyMMdd}_{id}.xlsx";
            var sheetUrl = FileHandeler.SaveExcelFile(excelSheet, _env, fileName);
            var ExelFileData = new SchoolReadersFile
            {
                FileName = fileName,
                FilePath = sheetUrl,
                SchoolId = model.SchoolId,
            };
            await _RFIDService.SaveFileAsync(ExelFileData);
            var fullSheetUrl = FileHandeler.GetFullUrl(_configuration, sheetUrl);
            return Ok(new OperationResultModel
            {
                IsSuccess = true,
                Message = $"Readers are paired successfully.\nYou can download it from {fullSheetUrl}"
            });
        }


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("school-readers-files")]
        [ProducesResponseType(typeof(IReadOnlyList<SchoolDevicesFileDto?>), StatusCodes.Status200OK)]

        public async Task<ActionResult<IReadOnlyList<SchoolDevicesFileDto?>>> GetAll()
        {
            var files = await _RFIDService.GetAllFilesAsync();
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


        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPut("unpair-school/{readerId}")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> UnpairFromSchool(int readerId)
        {
            var result = await _RFIDService.UnpairFromSchoolAsync(readerId);

            return Ok(result);
        }


        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> DeleteReader(int id)
        {
            var result = await _RFIDService.DeleteAsync(id);
            return Ok(result);
        }


        [HttpPost("create-event")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        [ApiExplorerSettings(GroupName = "parent")]
        public async Task<ActionResult<OperationResultModel>> ReceiveRFIDEvent(RFIDEventRequestDto model)
        {
            var apiKey = Request.Headers["X-API-KEY"].FirstOrDefault();
            var config = _configuration["HardwareSecurity:RFIDKey"];
            if (string.IsNullOrEmpty(apiKey) || !apiKey.Equals(config))
                return Unauthorized(new ApiResponse(401));

            var success = await _RFIDService.ReceiveRFIDEventAsync(model.DeviceIdentifier, model.ReaderIdentifier, model.EventTypes);

            if (!success)
                return Ok(new OperationResultModel { IsSuccess = false });

            return Ok(new OperationResultModel { IsSuccess = true });
        }

    }
}
