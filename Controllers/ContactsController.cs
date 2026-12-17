using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PhoneBookApp.Data;
using PhoneBookApp.Models;
namespace PhoneBookApp.Controllers
{
    [Authorize]
    public class ContactsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ContactsController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Contacts.Include(c => c.Team).ToListAsync();

            return View(list);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var contact = await _db.Contacts.FindAsync(id);
            if (contact == null) return NotFound();
            return View(contact);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Teams = new SelectList(_db.Teams.ToList(), "Id", "Name");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Contacts contact)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Teams = new SelectList(_db.Teams.ToList(), "Id", "Name");
                return View(contact);
            }

            _db.Add(contact);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var c = await _db.Contacts.FindAsync(id);
            if (c == null) return NotFound();
            ViewBag.Teams = new SelectList(_db.Teams, "Id", "Name", c.TeamId);
            return View(c);
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(Contacts contact)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Teams = new SelectList(_db.Teams, "Id", "Name", contact.TeamId);
                return View(contact);
            }

            _db.Update(contact);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var c = await _db.Contacts.FindAsync(id);
            if (c == null) return NotFound();
            return View(c);
        }

        // Silme yalnızca onay formundan (POST) yapılır; bağlantıya tıklatmak kayıt silemez
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var c = await _db.Contacts.FindAsync(id);
            if (c == null) return NotFound();
            _db.Contacts.Remove(c);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

