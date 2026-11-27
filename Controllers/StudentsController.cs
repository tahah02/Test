using ChannelApp.DTOs;
using ChannelApp.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ChannelApp.Controllers
{
    [ApiController]
    [Route("api/v1/students")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpPost]
        public async Task<ActionResult<StudentResponseDto>> CreateAsync([FromBody] CreateStudentRequestDto request, CancellationToken cancellationToken)
        {
            if (request.Name != null && request.Name.EnumerateRunes().Count() > 100)
            {
                ModelState.AddModelError("Name", "Name cannot exceed 100 Unicode scalar values.");
                return BadRequest(ModelState);
            }

            if (request.Email != null && request.Email.Length > 255)
            {
                ModelState.AddModelError("Email", "Email cannot exceed 255 characters.");
                return BadRequest(ModelState);
            }

            var result = await _studentService.CreateStudentAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetByIdAsync), new { id = result.Id }, result);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<StudentResponseDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var student = await _studentService.GetByIdAsync(id, cancellationToken);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }
    }
}
