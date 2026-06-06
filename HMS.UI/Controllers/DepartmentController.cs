using HMS.BLL.Dtos;
using HMS.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HMS.UI.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;
        private readonly IHospitalService _hospitalService;

        public DepartmentController(IDepartmentService departmentService, IHospitalService hospitalService)
        {
            _departmentService = departmentService;
            _hospitalService = hospitalService;
        }

        public async Task<IActionResult> Index()
        {
            var departments = await _departmentService.GetAllAsync();
            return View(departments);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var hospitals = await _hospitalService.GetAllAsync();
            ViewBag.Hospitals = hospitals;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(DepartmentDto department)
        {
            if (ModelState.IsValid)
            {
                await _departmentService.CreateAsync(department);
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }
    }
}
