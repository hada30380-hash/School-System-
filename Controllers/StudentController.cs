using LAB100.Data;
using LAB100.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LAB100.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public StudentController(AppDbContext db, IWebHostEnvironment env) { _db = db; _env = env; }

        public async Task<IActionResult> Index(string? q)
        {
            var query = _db.Students.Include(x => x.Department).AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.name.Contains(q));
            ViewData["q"] = q;
            return View(await query.OrderBy(x => x.name).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            await LoadLists();
            return View(new Student());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student item, IFormFile? photo)
        {
            if (photo != null && !Photo.IsValid(photo))
                ModelState.AddModelError("", "រូបភាពត្រូវជា jpg, png, webp និងតូចជាង 2MB");
            if (!ModelState.IsValid) { await LoadLists(); return View(item); }
            if (photo != null) item.image = await Photo.SaveAsync(photo, _env, "students");
            _db.Add(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.Students.FindAsync(id);
            if (item == null) return NotFound();
            await LoadLists();
            return View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student item, IFormFile? photo)
        {
            if (id != item.student_id) return NotFound();
            if (photo != null && !Photo.IsValid(photo))
                ModelState.AddModelError("", "រូបភាពត្រូវជា jpg, png, webp និងតូចជាង 2MB");
            if (!ModelState.IsValid) { await LoadLists(); return View(item); }
            item.image = photo != null
                ? await Photo.SaveAsync(photo, _env, "students")
                : await _db.Students.Where(x => x.student_id == id).Select(x => x.image).FirstOrDefaultAsync();
            _db.Update(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.Students.FindAsync(id);
            return item == null ? NotFound() : View("ConfirmDelete", item.name);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.Students.FindAsync(id);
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
