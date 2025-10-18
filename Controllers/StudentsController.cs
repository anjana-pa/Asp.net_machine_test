using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentRegistrationApp.Data;
using StudentRegistrationApp.Models;

namespace StudentRegistrationApp.Controllers
{
    [Authorize]
    public class StudentsController : Controller
    {
        private readonly AppDbContext _db;
        public StudentsController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            var students = await _db.Students
                .Include(s => s.Qualifications)
                .OrderByDescending(s => s.Id)
                .ToListAsync();
            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Student { DOB = DateTime.Now.AddYears(-18) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student model, List<Qualification>? qualifications)
        {
            if (string.IsNullOrWhiteSpace(model.FirstName))
                ModelState.AddModelError(nameof(model.FirstName), "First name is required.");
            if (model.Age <= 0) ModelState.AddModelError(nameof(model.Age), "Age is required.");
            if (model.DOB == default) ModelState.AddModelError(nameof(model.DOB), "Date of birth is required.");
            if (string.IsNullOrWhiteSpace(model.Gender)) ModelState.AddModelError(nameof(model.Gender), "Gender is required.");
            if (string.IsNullOrWhiteSpace(model.Email)) ModelState.AddModelError(nameof(model.Email), "Email is required.");
            if (string.IsNullOrWhiteSpace(model.Phone)) ModelState.AddModelError(nameof(model.Phone), "Phone is required.");

            if (!ModelState.IsValid) return View(model);

            if (qualifications != null && qualifications.Any())
            {
                foreach (var q in qualifications)
                {
                    if (!string.IsNullOrWhiteSpace(q.Course))
                        model.Qualifications.Add(q);
                }
            }

            _db.Students.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Student registered. StudentId: {model.StudentId}";
            return RedirectToAction(nameof(Index));
        }
    }
}
