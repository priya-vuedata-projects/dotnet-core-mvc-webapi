using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using MVCLearning.Data;
using MVCLearning.Filters;
using MVCLearning.Models;

namespace MVCLearning.Controllers
{
    [LogActionFilter]
    [AddAppHeaderFilter]
    [CustomExceptionFilter]
    [Route("Students")]
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;

        public StudentsController(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        // GET: /Students
        [Route("List")]
        public async Task<IActionResult> Index()
        {
            var lastViewed = HttpContext.Session.GetString("LastViewedStudent");
            ViewBag.LastViewedStudent = lastViewed;

            //var students = await _context.Students.ToListAsync();

            const string cacheKey = "StudentList";
            List<Student>? students;

            if (!_cache.TryGetValue(cacheKey, out students))
            {
                students = await _context.Students.ToListAsync();

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(2));

                _cache.Set(cacheKey, students, cacheOptions);
                ViewBag.CacheStatus = "Loaded from Database";
            }
            else
            {
                ViewBag.CacheStatus = "Loaded from Cache";
            }

            return View(students);
        }

        // GET: /Students/Details/1
        [Route("Details/njkgh4124hg5h4g5451889{id}njsdksdk454")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FirstOrDefaultAsync(m => m.Id == id);
            if (student == null) return NotFound();

            HttpContext.Session.SetString("LastViewedStudent", student.Name);

            return View(student);
        }

        // GET: /Students/Create
        [Route("Create")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Students/Create
        [Route("Create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();

                _cache.Remove("StudentList");

                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: /Students/Edit/1
        [HttpGet]
        [Route("Edit/njkgh4124hg5h4g5451889{id}njsdksdk454")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            return View(student);
        }

        // POST: /Students/Edit/1
        
        [HttpPost]
        [Route("Edit/njkgh4124hg5h4g5451889{id}njsdksdk454")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(student);
                await _context.SaveChangesAsync();

                _cache.Remove("StudentList");

                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: /Students/Delete/1
        [Route("Delete/njkgh4124hg5h4g5451889{id}njsdksdk454")]
        [CustomAuthorizationFilter]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FirstOrDefaultAsync(m => m.Id == id);
            if (student == null) return NotFound();

            return View(student);
        }

        // POST: /Students/Delete/1
        [HttpPost, ActionName("Delete")]
        [Route("Delete/njkgh4124hg5h4g5451889{id}njsdksdk454")]
        [ValidateAntiForgeryToken]
        [CustomAuthorizationFilter]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();

                _cache.Remove("StudentList");
            }
            return RedirectToAction(nameof(Index));
        }

        [Route("GenerateError")]
        public IActionResult GenerateError()
        {
            throw new Exception("Test exception to check CustomExceptionFilter!");
        }

        [HttpGet]
        [Route("FilterStudents")]
        public async Task<IActionResult> FilterStudents(string searchTerm)
        {
            var students = await _context.Students
                .Where(s => string.IsNullOrEmpty(searchTerm) || s.Name.Contains(searchTerm))
                .ToListAsync();

            return PartialView("_StudentTable", students);
        }

    }
}
