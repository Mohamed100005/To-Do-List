using Microsoft.AspNetCore.Mvc;
using To_Do_List_Project.Data;
using To_Do_List_Project.Models;

namespace To_Do_List_Project.Controllers {
    public class CreateController : Controller {
        private readonly ApplicationDbContext _context = new();
        public IActionResult Index() {
            var tasks = _context.Tasks.ToList();
            ViewData["name"] = Request.Cookies["name"];
            return View(tasks);
        }
        public IActionResult Create() {
            return View();
        }
        [HttpPost]
        public IActionResult Create(string name) {
            TempData["name"] = name;
            return RedirectToAction(nameof(Index));
        }
        public IActionResult CreateNew() {
            
            return View();
        }
        [HttpPost]
        public IActionResult CreateNew(int id, string title, string description, DateTime deadline) {
            _context.Tasks.Add(new() {
                Title = title,
                Description = description,
                Deadline = deadline
            });
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int taskId) {
            var task = _context.Tasks.Find(taskId);
            return View(task);
        }
        [HttpPost]
        public IActionResult Edit(Tasks task) {
            _context.Tasks.Update(task);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int taskId) {
            _context.Tasks.Remove(_context.Tasks.Find(taskId));
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
