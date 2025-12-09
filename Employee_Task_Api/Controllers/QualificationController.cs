using Employee_Task_Api.BLL.Dto;
using Employee_Task_Api.BLL.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Task_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QualificationController : ControllerBase
    {
        private readonly IQualificationService _qualificationService;
        private readonly IWebHostEnvironment _env;

        public QualificationController(IQualificationService qualificationService, IWebHostEnvironment env)
        {
            _qualificationService = qualificationService;
            _env = env;
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployeeId(int employeeId)
        {
            var qualifications = await _qualificationService.GetByEmployeeIdAsync(employeeId);
            if (!qualifications.Any())
                return NotFound(new { message = "No qualifications found for this employee." });

            return Ok(qualifications);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Add([FromForm] QualificationDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await dto.ImageFile.CopyToAsync(stream);

                dto.Image = "/uploads/" + uniqueFileName;
            }

            var id = await _qualificationService.AddAsync(dto);
            return Ok(new { message = "Qualification added successfully", id });
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(int id, [FromForm] QualificationDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await dto.ImageFile.CopyToAsync(stream);

                dto.Image = "/uploads/" + uniqueFileName;
            }

            await _qualificationService.UpdateAsync(id, dto);
            return Ok(new { message = "Qualification updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _qualificationService.DeleteAsync(id);
            return Ok(new { message = "Qualification deleted successfully" });
        }

        [HttpGet("qualification-list")]
        public async Task<IActionResult> GetQualificationLists()
        {
            var list = await _qualificationService.GetAllQualificationListsAsync();
            return Ok(list);
        }

        [HttpGet("qualification-list/{id}")]
        public async Task<IActionResult> GetQualificationListById(int id)
        {
            var item = await _qualificationService.GetQualificationListByIdAsync(id);
            if (item == null) return NotFound(new { message = "Qualification list item not found" });

            return Ok(item);
        }
    }
}
