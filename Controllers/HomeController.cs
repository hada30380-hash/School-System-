using LAB100.Data;
using LAB100.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace LAB100.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            ViewBag.Counts = new Dictionary<string, int>
            {
                ["Department"] = await _db.Departments.CountAsync(),
                ["Student"] = await _db.Students.CountAsync(),
                ["Teacher"] = await _db.Teachers.CountAsync()
            };
            return View();
        }
    }
}
