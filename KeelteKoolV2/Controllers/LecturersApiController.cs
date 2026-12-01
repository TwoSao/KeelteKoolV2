using KeelteKoolV2.Core.DTO;
using KeelteKoolV2.Core.ServiceInterface;
using KeelteKoolV2.Data;
using Microsoft.AspNetCore.Mvc;

namespace KeelteKoolV2.Controllers
{
    [ApiController]
    [Route("api/lecturers")]
    public class LecturersApiController : ControllerBase
    {
        private readonly KeelteKoolV2Context _context;
        private readonly ILecturersServices _lecturersServices;

        public LecturersApiController(KeelteKoolV2Context context, ILecturersServices lecturersServices)
        {
            _context = context;
            _lecturersServices = lecturersServices;
        }

        // GET /api/lecturers
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Lecturers.OrderBy(x => x.LastName).ToList());
        }

        // GET /api/lecturers/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var lecturer = await _lecturersServices.DetailAsync(id);
            if (lecturer == null)
            {
                return NotFound();
            }
            return Ok(lecturer);
        }

        // POST /api/lecturers
        [HttpPost]
        public async Task<IActionResult> Create(LecturerRequest request)
        {
            var dto = new LecturerDTO
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Qualifications = request.Qualifications
            };

            var created = await _lecturersServices.Create(dto);
            if (created == null)
            {
                return BadRequest("FirstName and LastName are required");
            }
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT /api/lecturers/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, LecturerRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName))
            {
                return BadRequest("FirstName and LastName are required");
            }

            var existing = await _lecturersServices.DetailAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            var dto = new LecturerDTO
            {
                Id = id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Qualifications = request.Qualifications,
                UserID = existing.UserID,
                CreatedAt = existing.CreatedAt
            };

            var updated = await _lecturersServices.Update(dto);
            return Ok(updated);
        }

        // DELETE /api/lecturers/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _lecturersServices.Delete(id);
            if (deleted == null)
            {
                return NotFound();
            }
            return NoContent();
        }
    }

    public class LecturerRequest
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Qualifications { get; set; } = "";
    }
}
