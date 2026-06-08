using Microsoft.AspNetCore.Mvc;
using btbuoi6.Models;
using System.Collections.Generic;
using System.Linq;

namespace btbuoi6.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> _students = new List<Student>
        {
            new Student { Id = 1, Name = "Nguyen Van A", Email = "a@example.com", Phone = "0123456789" },
            new Student { Id = 2, Name = "Tran Thi B", Email = "b@example.com", Phone = "0987654321" }
        };

        public IActionResult Index()
        {
            return View(_students);
        }

        public IActionResult Detail(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            return View(student);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student model)
        {
            if (!ModelState.IsValid) return View(model);
            model.Id = (_students.Any() ? _students.Max(s => s.Id) : 0) + 1;
            _students.Add(model);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student model)
        {
            if (!ModelState.IsValid) return View(model);
            var student = _students.FirstOrDefault(s => s.Id == model.Id);
            if (student == null) return NotFound();
            student.Name = model.Name;
            student.Email = model.Email;
            student.Phone = model.Phone;
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            _students.Remove(student);
            return RedirectToAction(nameof(Index));
        }
    }
}
