using MVCLearning.Models;
using Microsoft.AspNetCore.Mvc;

namespace MVCLearning.ViewComponents
{
    public class TopStudentsViewComponent : ViewComponent
    {
        // Simulated data source (same data used in StudentsController)
        private static List<Student> _students = new List<Student>
        {
            new Student { Id = 1, Name = "Priya", Age = 22, Email = "priya@example.com", EnrollmentDate = DateTime.Now.AddDays(-40) },
            new Student { Id = 2, Name = "Arjun", Age = 24, Email = "arjun@example.com", EnrollmentDate = DateTime.Now.AddDays(-25) },
            new Student { Id = 3, Name = "Nisha", Age = 23, Email = "nisha@example.com", EnrollmentDate = DateTime.Now.AddDays(-20) },
            new Student { Id = 4, Name = "Rahul", Age = 25, Email = "rahul@example.com", EnrollmentDate = DateTime.Now.AddDays(-10) }
        };

        public IViewComponentResult Invoke()
        {
            // Order by recent enrollment date
            var topStudents = _students
                .OrderByDescending(s => s.EnrollmentDate)
                .Take(3)
                .ToList();

            return View(topStudents);
        }
    }
}
