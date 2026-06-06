using HMS.BLL.Dtos;
using HMS.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HMS.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HospitalsController : ControllerBase
    {
        private readonly IHospitalService _hospitalService;

        public HospitalsController(IHospitalService hospitalService)
        {
            _hospitalService = hospitalService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var hospitals = await _hospitalService.GetAllAsync();
            return Ok(hospitals);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var hospital = await _hospitalService.GetByIdAsync(id);
            if (hospital == null)
            {
                return NotFound();
            }
            return Ok(hospital);
        }
        [HttpPost]
        public async Task<IActionResult> Create(HospitalDto hospitalDto)
        {
            var createdHospital = await _hospitalService.CreateAsync(hospitalDto);
            return CreatedAtAction(nameof(GetById), new { id = createdHospital.Id }, createdHospital);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, HospitalDto hospitalDto)
        {
            if (id != hospitalDto.Id)
            {
                return BadRequest();
            }
            var updatedHospital = await _hospitalService.UpdateAsync(hospitalDto);
            return Ok(updatedHospital);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _hospitalService.DeleteAsync(id);
            return NoContent();
        }
    }
}
