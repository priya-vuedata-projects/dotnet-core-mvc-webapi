using MVCLearning.Models;
using Microsoft.AspNetCore.Mvc;

namespace MVCLearning.Controllers
{
    
    public class StudentsController : Controller
    {
        // Simulate in-memory data
        private static List<Student> _students = new List<Student>
        {
            new Student { Id = 1, Name = "Priya", Age = 22, Email = "priya@example.com", EnrollmentDate = DateTime.Now.AddMonths(-3) },
            new Student { Id = 2, Name = "Arjun", Age = 24, Email = "arjun@example.com", EnrollmentDate = DateTime.Now.AddMonths(-1) }
        };

        // GET: /Students
        [Route("List")]
        public IActionResult Index()
        {
            return View(_students);
        }

        // GET: /Students/Details/1
        [Route("Details/njkgh4124hg5h4g5451889{id}njsdksdk454")]
        public IActionResult Details(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            return View(student);
        }

        // GET: /Students/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Students/Create
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                student.Id = _students.Max(s => s.Id) + 1;
                _students.Add(student);
                TempData["Success"] = "Student created successfully!";
                return RedirectToAction("Index");
            }
            return View(student);
        }

        // GET: /Students/Edit/1
        public IActionResult Edit(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            return View(student);
        }

        // POST: /Students/Edit/1
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                var existing = _students.FirstOrDefault(s => s.Id == student.Id);
                if (existing != null)
                {
                    existing.Name = student.Name;
                    existing.Age = student.Age;
                    existing.Email = student.Email;
                    existing.EnrollmentDate = student.EnrollmentDate;
                }
                TempData["Success"] = "Student updated successfully!";
                return RedirectToAction("Index");
            }
            return View(student);
        }

        // GET: /Students/Delete/1
        public IActionResult Delete(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            return View(student);
        }

        // POST: /Students/Delete/1
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student != null)
                _students.Remove(student);

            TempData["Success"] = "Student deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
