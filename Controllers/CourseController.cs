// CourseController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ThirdTask.Data;
using ThirdTask.Models;
using ThirdTask.Models.ViewModel;

namespace ThirdTask.Controllers
{
    public class CourseController : Controller
    {
        private readonly AppDbContext _db;

        // Constructor -  DbContext 
        public CourseController(AppDbContext dbContext)
        {
            _db = dbContext;
        }

        // show courses
        public IActionResult Index(string category)
        {
            var allCourses = _db.Courses.ToList();

            var allCategories = _db.Courses
                                   .Select(c => c.Category)
                                   .Distinct()
                                   .ToList();

            // Filter
            if (!string.IsNullOrWhiteSpace(category) &&
                Enum.TryParse<CourseCategory>(category, out var parsed))
            {
                allCourses = allCourses
                             .Where(c => c.Category == parsed)
                             .ToList();
            }

            ViewBag.Categories = new SelectList(allCategories);
            ViewBag.SelectedCategory = category;

            return View(allCourses);
        }

        // details of courses
        public IActionResult Details(Guid id)
        {
            var selectedCourse = _db.Courses
                                    .FirstOrDefault(c => c.Id == id);

            if (selectedCourse == null)
                return NotFound();

            var detailsVM = new CourseVM(
                selectedCourse.Name,
                selectedCourse.Description,
                selectedCourse.Category.ToString(),
                selectedCourse.StartDate,
                selectedCourse.EndDate,
                selectedCourse.Instructors.FirstOrDefault()?.Id ?? 0
            );

            return View(detailsVM);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(Enum.GetValues(typeof(CourseCategory)));
            return View();
        }

        // new course
        [HttpPost]
        public IActionResult Create(Course model)
        {
            if (ModelState.IsValid)
            {
                model.Id = Guid.NewGuid(); // uniqu id
                _db.Courses.Add(model);
                _db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(Enum.GetValues(typeof(CourseCategory)));
            return View(model);
        }
    }
}
