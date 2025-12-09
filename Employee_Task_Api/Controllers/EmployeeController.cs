using Employee_Task_Api.BLL.Dto;
using Employee_Task_Api.BLL.Services.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Task_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _service.GetAllAsync();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _service.GetByIdAsync(id);
            if (employee == null)
                return NotFound(new { message = "Employee not found" });

            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromForm] EmployeeFormDTO formDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string photoPath = null;
            if (formDto.Photo != null && formDto.Photo.Length > 0)
            {
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                Directory.CreateDirectory(uploads);
                var fileName = $"emp_{Guid.NewGuid()}{Path.GetExtension(formDto.Photo.FileName)}";
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                    await formDto.Photo.CopyToAsync(stream);

                photoPath = $"/images/{fileName}";
            }

            var dto = new EmployeeDTO
            {
                FirstName = formDto.FirstName,
                LastName = formDto.LastName,
                Email = formDto.Email,
                Phone = formDto.Phone,
                Address = formDto.Address,
                CountryId = formDto.CountryId,
                StateId = formDto.StateId,
                CityId = formDto.CityId,
                Photo = photoPath
            };

            var id = await _service.AddAsync(dto);
            Console.WriteLine($"CityId Received = {formDto.CityId}");

            return Ok(new { message = "Employee added successfully", id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] EmployeeFormDTO formDto)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound(new { message = "Employee not found" });

            string photoPath = existing.Photo;
            if (formDto.Photo != null && formDto.Photo.Length > 0)
            {
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                Directory.CreateDirectory(uploads);
                var fileName = $"emp_{Guid.NewGuid()}{Path.GetExtension(formDto.Photo.FileName)}";
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                    await formDto.Photo.CopyToAsync(stream);

                photoPath = $"/images/{fileName}";
            }

            var dto = new EmployeeDTO
            {
                FirstName = formDto.FirstName,
                LastName = formDto.LastName,
                Email = formDto.Email,
                Phone = formDto.Phone,
                Address = formDto.Address,
                CountryId = formDto.CountryId,
                StateId = formDto.StateId,
                CityId = formDto.CityId,
                Photo = photoPath
            };

            await _service.UpdateAsync(id, dto);
            return Ok(new { message = "Employee updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound(new { message = "Employee not found" });

            await _service.DeleteAsync(id);
            return Ok(new { message = "Employee deleted successfully" });
        }
    }
}
