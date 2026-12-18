using CivicFix.Data;
using CivicFix.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CivicFix.Controllers;

[Authorize]
public class ComplaintsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly UserManager<IdentityUser> _userManager;

    public ComplaintsController(ApplicationDbContext context, IWebHostEnvironment env, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _env = env;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var list = await _context.Complaints
            .Include(c => c.Category)
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
        return View(list);
    }

    public IActionResult Create()
    {
        ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Complaint complaint, IFormFile? image)
    {
        ModelState.Remove("UserId");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View(complaint);
        }

        if (image != null && image.Length > 0)
        {
            var ext = Path.GetExtension(image.FileName).ToLower();
            var allowed = new[] { ".jpg", ".jpeg", ".png" };
            if (!allowed.Contains(ext))
            {
                ModelState.AddModelError("", "Sirf jpg/png photo allowed hai.");
                ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
                return View(complaint);
            }

            var folder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(folder);
            var fileName = Guid.NewGuid() + ext;
            using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            await image.CopyToAsync(stream);
            complaint.ImagePath = "/uploads/" + fileName;
        }

        complaint.UserId = _userManager.GetUserId(User)!;
        complaint.Status = ComplaintStatus.Pending;
        complaint.CreatedAt = DateTime.Now;

        _context.Complaints.Add(complaint);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}