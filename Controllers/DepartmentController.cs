using LAB100.Data;
using LAB100.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LAB100.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly AppDbContext _db;
        public DepartmentController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> Index(string? q)
        {
            var query = _db.Departments.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.department_name.Contains(q));
            ViewData["q"] = q;
            return View(await query.OrderBy(x => x.department_name).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            await LoadLists();
            return View(new Department());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department item)
        {
            if (!ModelState.IsValid) { await LoadLists(); return View(item); }
            _db.Add(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.Departments.FindAsync(id);
            if (item == null) return NotFound();
            await LoadLists();
            return View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Department item)
        {
            if (id != item.department_id) return NotFound();
            if (!ModelState.IsValid) { await LoadLists(); return View(item); }
            _db.Update(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.Departments.FindAsync(id);
            return item == null ? NotFound() : View("ConfirmDelete", item.department_name);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.Departments.FindAsync(id);
            if (item == null) return NotFound();
            _db.Remove(item);
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateException) { TempData["Error"] = "មិនអាចលុបបានទេ ព្រោះមានទិន្នន័យផ្សេងកំពុងប្រើវា"; }
            return RedirectToAction(nameof(Index));
        }

        private Task LoadLists()
        {
            return Task.CompletedTask;
        }
    }
}
