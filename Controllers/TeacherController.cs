using LAB100.Data;
using LAB100.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LAB100.Controllers
{
    public class TeacherController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public TeacherController(AppDbContext db, IWebHostEnvironment env) { _db = db; _env = env; }

        public async Task<IActionResult> Index(string? q)
        {
            var query = _db.Teachers.Include(x => x.Department).AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.name.Contains(q));
            ViewData["q"] = q;
            return View(await query.OrderBy(x => x.name).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            await LoadLists();
            return View(new Teacher());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Teacher item, IFormFile? photo)
        {
            if (photo != null && !Photo.IsValid(photo))
                ModelState.AddModelError("", "រូបភាពត្រូវជា jpg, png, webp និងតូចជាង 2MB");
            if (!ModelState.IsValid) { await LoadLists(); return View(item); }
            if (photo != null) item.image = await Photo.SaveAsync(photo, _env, "teachers");
            _db.Add(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.Teachers.FindAsync(id);
            if (item == null) return NotFound();
            await LoadLists();
            return View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Teacher item, IFormFile? photo)
        {
            if (id != item.teacher_id) return NotFound();
            if (photo != null && !Photo.IsValid(photo))
                ModelState.AddModelError("", "រូបភាពត្រូវជា jpg, png, webp និងតូចជាង 2MB");
            if (!ModelState.IsValid) { await LoadLists(); return View(item); }
            item.image = photo != null
                ? await Photo.SaveAsync(photo, _env, "teachers")
                : await _db.Teachers.Where(x => x.teacher_id == id).Select(x => x.image).FirstOrDefaultAsync();
            _db.Update(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.Teachers.FindAsync(id);
            return item == null ? NotFound() : View("ConfirmDelete", item.name);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.Teachers.FindAsync(id);
            if (item == null) return NotFound();
            _db.Remove(item);
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateException) { TempData["Error"] = "មិនអាចលុបបានទេ ព្រោះមានទិន្នន័យផ្សេងកំពុងប្រើវា"; }
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadLists()
        {
            ViewBag.department_id = new SelectList(await _db.Departments.ToListAsync(), "department_id", "department_name");
        }
    }
}
