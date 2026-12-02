using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using To_Do_lList_System.DataAccess;
using To_Do_lList_System.Models;

namespace To_Do_lList_System.Areas.To_Do_List.Controllers
{
    [Area("To_Do_List")]
    public class HomeController : Controller
    {
        ApplicationDbContext _context = new DataAccess.ApplicationDbContext();
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(string name)
        {
            if(string.IsNullOrEmpty(name))
            {
                return View();
            }
            name = name.Trim();
            var user = _context.Users.FirstOrDefault(u => u.Name == name);
            if(user == null)
            {
                user = new User { Name = name };
                _context.Users.Add(user);
                _context.SaveChanges();

            }
            return RedirectToAction("Index", "Task", new { UserId = user.Id });


        }

        

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
