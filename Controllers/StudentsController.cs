using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using StudentApi.Services;
using StudentApi.DTOs;
using StudentApi.Models;
using AutoMapper;

namespace StudentApi.Controllers
{
    [ApiController]
    
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;
        private readonly IMapper _mapper;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(
            IStudentService service,
            IMapper mapper,
            ILogger<StudentsController> logger)
        {
            _service = service;
            _mapper = mapper;
            _logger = logger;
        }

        // ✅ GET ALL
        [HttpGet]
        public IActionResult GetAll()
        {
            _logger.LogInformation("Fetching all students");
            return Ok(_service.GetAll());
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var student = _service.GetById(id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // ✅ CREATE
        [HttpPost]
        public IActionResult Create([FromBody] StudentDto dto)
        {
            var student = _mapper.Map<Student>(dto);

            _service.Add(student);

            return Ok(student);
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] StudentDto dto)
        {
            var student = _service.GetById(id);

            if (student == null)
                return NotFound();

            _mapper.Map(dto, student);
            _service.Update(student);

            return Ok(student);
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = _service.GetById(id);

            if (student == null)
                return NotFound();

            _service.Delete(id);

            return Ok("Deleted successfully");
        }
    }
}