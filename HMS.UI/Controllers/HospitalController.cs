using HMS.BLL.Dtos;
using HMS.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HMS.UI.Controllers
{
    public class HospitalController : Controller
    {
        private readonly IHospitalService _hospitalService;
        private readonly ILogger<HospitalController> _logger;

        public HospitalController(IHospitalService hospitalService, ILogger<HospitalController> logger)
        {
            _hospitalService = hospitalService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var hospitals = await _hospitalService.GetAllAsync();
            _logger.LogInformation("Fetched {Count} hospitals", hospitals.Count());

            return View(hospitals);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HospitalDto hospitalDto)
        {
            _logger.LogInformation("Creating hospital with name: {Name}, {Date}", hospitalDto.Name, DateTime.Now);
            // Additional logging can be dated here for other properties if needed
            
            if (!ModelState.IsValid)
            {
                return View(hospitalDto);
            }

            await _hospitalService.CreateAsync(hospitalDto);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var hospital = await _hospitalService.GetByIdAsync(id);
            if (hospital == null)
            {
                return NotFound();
            }
            return View(hospital);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(HospitalDto hospitalDto)
        {
            if (!ModelState.IsValid)
            {
                return View(hospitalDto);
            }

            await _hospitalService.UpdateAsync(hospitalDto);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var hospital = await _hospitalService.GetByIdAsync(id);
            if (hospital == null)
            {
                return NotFound();
            }
            return View(hospital);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(HospitalDto hospitalDto)
        {
            await _hospitalService.DeleteAsync(hospitalDto.Id);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var hospital = await _hospitalService.GetByIdAsync(id);
            if (hospital == null)
            {
                return NotFound();
            }
            return View(hospital);
        }
    }
}
