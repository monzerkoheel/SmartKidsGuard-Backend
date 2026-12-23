using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartKidsGuard.API.DTOs.School;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;

namespace SmartKidsGuard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SchoolController : ControllerBase
    {
        private readonly ISchoolService _schoolService;
        private readonly IMapper _mapper;

        public SchoolController(ISchoolService schoolService, IMapper mapper)
        {
            _schoolService = schoolService;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ApiExplorerSettings(GroupName = "admin")]
        [ProducesResponseType(typeof(SchoolDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<SchoolDto>>> GetAll([FromQuery] string? search)
        {
            var schools = await _schoolService.GetAllAsync(search);
            return Ok(_mapper.Map<IEnumerable<SchoolDto>>(schools));
        }

        [HttpGet("dropdown")]
        [Authorize(Roles = "Parent,Admin,SuperAdmin")]
        [ProducesResponseType(typeof(SimpleSchoolDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<SimpleSchoolDto>>> GetAll()
        {
            var schools = await _schoolService.GetAllAsync(null);
            return Ok(_mapper.Map<IEnumerable<SimpleSchoolDto>>(schools));
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ApiExplorerSettings(GroupName = "admin")]
        [ProducesResponseType(typeof(SchoolDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SchoolDto>> GetById(int id)
        {
            var school = await _schoolService.GetByIdAsync(id);
            return Ok(_mapper.Map<SchoolDto>(school));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ApiExplorerSettings(GroupName = "admin")]
        [ProducesResponseType(typeof(SchoolDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SchoolDto>> Create(CreateSchoolDto dto)
        {
            var school = _mapper.Map<School>(dto);
            var created = await _schoolService.CreateAsync(school);

            return Ok(_mapper.Map<SchoolDto>(created));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ApiExplorerSettings(GroupName = "admin")]
        [ProducesResponseType(typeof(SchoolDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<SchoolDto>> Update(int id, CreateSchoolDto dto)
        {
            var school = _mapper.Map<School>(dto);
            var updated = await _schoolService.UpdateAsync(id, school);

            return Ok(_mapper.Map<SchoolDto>(updated));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin")]
        [ApiExplorerSettings(GroupName = "admin")]
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        public async Task<ActionResult<OperationResultModel>> Delete(int id)
        {
            var deleted = await _schoolService.DeleteAsync(id);
            return Ok(new OperationResultModel { IsSuccess = deleted.IsSuccess, Message = deleted.Message });
        }
    }
}
