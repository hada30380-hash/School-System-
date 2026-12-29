using LAB100.Data;
using LAB100.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LAB100.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly AppDbContext _db;
        public UsersController(AppDbContext db) => _db = db;

        public IActionResult Create() => View(new LoginViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var name = model.UserName.Trim();
            if (model.Password.Length < 8)
                ModelState.AddModelError("", "Password ត្រូវមានយ៉ាងតិច ៨ តួ");
            if (await _db.AppUsers.AnyAsync(u => u.UserName == name))
                ModelState.AddModelError("", "Username នេះមានរួចហើយ");
            if (!ModelState.IsValid) return View(model);

            var user = new AppUser { UserName = name };
            user.PasswordHash = new PasswordHasher<AppUser>().HashPassword(user, model.Password);
            _db.Add(user);
            await _db.SaveChangesAsync();
            TempData["Message"] = $"បានបង្កើត User {name}";
            return RedirectToAction(nameof(Create));
        }
    }
}
