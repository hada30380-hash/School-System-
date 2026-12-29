using LAB100.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LAB100.Controllers
{
    public class ProfileController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public ProfileController(AppDbContext db, IWebHostEnvironment env) { _db = db; _env = env; }

        public IActionResult Index() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(IFormFile? photo)
        {
            if (photo == null || !Photo.IsValid(photo))
            {
                ModelState.AddModelError("", "សូមជ្រើសរូប jpg, png ឬ webp តូចជាង 2MB");
                return View();
            }
            var user = await _db.AppUsers.FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);
            if (user == null) return NotFound();
            user.Image = await Photo.SaveAsync(photo, _env, "users");
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
