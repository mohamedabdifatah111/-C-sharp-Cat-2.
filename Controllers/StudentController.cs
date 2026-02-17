using Microsoft.AspNetCore.Mvc;
using StudentApplication.Models;
using StudentApplication.Data;
using System.Linq;

namespace StudentApplication.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;
        public StudentController(ApplicationDbContext context) { _context = context; } // Dependency Injection

        // 1. LIST ALL: Shows everyone in the database
        public IActionResult Index()
        {
            var students = _context.Students.ToList(); // Retrieves all records
            return View(students);
        }

        public IActionResult Apply() => View();

        [HttpPost]
        public IActionResult Apply(Student student)
        {
            _context.Students.Add(student); // Stages the insert
            _context.SaveChanges();        // Commits to DB
            return RedirectToAction("Details", new { id = student.Id });
        }

        public IActionResult Details(int id)
        {
            var student = _context.Students.Find(id); // Locates by Primary Key
            return View(student);
        }

        // 2. EDIT (GET): Find the student and show their current data in a form
        public IActionResult Edit(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // 3. EDIT (POST): Save the updated changes back to SQL
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            _context.Update(student); // Tracks modified properties
            _context.SaveChanges();   // Pushes update to SQL
            return RedirectToAction("Index");
        }

        // 4. DELETE: Remove the student from the database
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student); // Marks for deletion
                _context.SaveChanges();            // Executes DELETE command
            }
            return RedirectToAction("Index");
        }
    }
}