using System.Security.Claims;
using LAB100.Data;
using LAB100.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LAB100.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher<AppUser> _hasher = new();
    public AccountController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Login() =>
        await _db.AppUsers.AnyAsync() ? View(new LoginViewModel()) : RedirectToAction(nameof(Setup));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(model);
        var name = model.UserName.Trim();
        var user = await _db.AppUsers.FirstOrDefaultAsync(u => u.UserName == name);
        if (user == null || _hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password)
                == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Username ឬ Password មិនត្រឹមត្រូវ");
            return View(model);
        }
        await SignInAsync(user);
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Setup() =>
        await _db.AppUsers.AnyAsync() ? RedirectToAction(nameof(Login)) : View(new LoginViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Setup(LoginViewModel model)
    {
        if (await _db.AppUsers.AnyAsync()) return RedirectToAction(nameof(Login));
        if (ModelState.IsValid && model.Password.Length < 8)
            ModelState.AddModelError("", "Password ត្រូវមានយ៉ាងតិច ៨ តួ");
        if (!ModelState.IsValid) return View(model);

        var user = new AppUser { UserName = model.UserName.Trim(), Role = "Admin" };
        user.PasswordHash = _hasher.HashPassword(user, model.Password);
        _db.Add(user);
        await _db.SaveChangesAsync();
        await SignInAsync(user);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    public IActionResult AccessDenied() =>
        Content("អ្នកគ្មានសិទ្ធិចូលទំព័រនេះទេ", "text/plain; charset=utf-8");

    private Task SignInAsync(AppUser user)
    {
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Role)
        }, CookieAuthenticationDefaults.AuthenticationScheme);
        return HttpContext.SignInAsync(new ClaimsPrincipal(identity));
    }
}