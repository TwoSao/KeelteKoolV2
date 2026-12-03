using KeelteKoolV2.Core.DTO;
using KeelteKoolV2.Core.ServiceInterface;
using Microsoft.AspNetCore.Mvc;

namespace KeelteKoolV2.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentsApiController : ControllerBase
    {
        private readonly IStudentsServices _studentsServices;

        public StudentsApiController(IStudentsServices studentsServices)
        {
            _studentsServices = studentsServices;
        }

        // GET /api/students
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _studentsServices.GetAll());
        }

        // GET /api/students/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var student = await _studentsServices.DetailAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        // POST /api/students
        [HttpPost]
        public async Task<IActionResult> Create(StudentRequest request)
        {
            var dto = new StudentDTO
            {
                FirstName = request.FirstName,
                LastName = request.LastName
            };

            var created = await _studentsServices.Create(dto);
            if (created == null)
            {
                return BadRequest("FirstName and LastName are required");
            }
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT /api/students/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, StudentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName))
            {
                return BadRequest("FirstName and LastName are required");
            }

            var existing = await _studentsServices.DetailAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            var dto = new StudentDTO
            {
                Id = id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                UserID = existing.UserID
            };

            var updated = await _studentsServices.Update(dto);
            return Ok(updated);
        }

        // DELETE /api/students/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _studentsServices.Delete(id);
            if (deleted == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }

    public class StudentRequest
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
    }
}
