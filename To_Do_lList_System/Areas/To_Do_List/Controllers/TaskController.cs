using Microsoft.AspNetCore.Mvc;
using To_Do_lList_System.DataAccess;
using To_Do_lList_System.Models;
using To_Do_lList_System.ViewModels;

namespace To_Do_lList_System.Areas.To_Do_List.Controllers
{
    [Area("To_Do_List")]
    public class TaskController : Controller
    {
       private readonly  ApplicationDbContext _context = new ApplicationDbContext();
        [HttpGet]
        public IActionResult Index(int UserId)
        {
            var tasks = _context.Tasks.Where(t => t.UserId == UserId).ToList();
            return View(tasks);
        }
        [HttpGet]
        public IActionResult Create(int userId)
        {
            var model = new TaskCreateViewModel
            {
                UserId = userId
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult Create(TaskCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var task = new Models.Task
                {
                    Name = model.Name,
                    Description = model.Description,
                    DueTime = model.DueTime,
                    UserId = model.UserId,
                    CreatedAt = DateTime.Now
                };
                if (model.File != null && model.File.Length > 0)
                {
                    var folderPath = Path.Combine("wwwroot", "uploads");

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    var filePath = Path.Combine(folderPath, model.File.FileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                         model.File.CopyTo(stream);
                    }

                    task.FilePath = filePath;
                }
                _context.Tasks.Add(task);
                _context.SaveChanges();
                return RedirectToAction("Index", new { UserId = model.UserId });
            }
            ViewBag.UserId = model.UserId;
            return View(model);
        }
        [HttpGet]
        public IActionResult Edit(int id, int userId)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.Id == id && t.UserId == userId);

            if (task == null)
            {
                return NotFound();
            }

            var model = new TaskCreateViewModel
            {
                Id = task.Id,
                Name = task.Name,
                Description = task.Description,
                DueTime = task.DueTime,
                UserId = task.UserId
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(TaskCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var task = _context.Tasks.FirstOrDefault(t => t.Id == model.Id && t.UserId == model.UserId);
                if (task == null)
                {
                    return NotFound();
                }
                task.Name = model.Name;
                task.Description = model.Description;
                task.DueTime = model.DueTime;
                if (model.File != null && model.File.Length > 0)
                {
                    var folderPath = Path.Combine("wwwroot", "uploads");

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    var filePath = Path.Combine(folderPath, model.File.FileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                         model.File.CopyTo(stream);
                    }

                    task.FilePath = filePath;
                }
                _context.SaveChanges();
                return RedirectToAction("Index", new { UserId = model.UserId });
            }
            ViewBag.UserId = model.UserId;
            return View(model);
        }
        [HttpPost]
        public IActionResult Delete(int id, int userId)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.Id == id && t.UserId == userId);
            if (task == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrEmpty(task.FilePath))
            {
                var fullPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    task.FilePath
                );

                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }

            _context.Tasks.Remove(task);
            _context.SaveChanges();
            return RedirectToAction("Index", new { UserId = userId });
        }

    }
}
