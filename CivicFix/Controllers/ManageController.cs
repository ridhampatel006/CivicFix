using CivicFix.Data;
using CivicFix.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CivicFix.Controllers;

[Authorize(Roles = "Admin,Officer")]
public class ManageController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public ManageController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(ComplaintStatus? status)
    {
        var query = _context.Complaints.Include(c => c.Category).AsQueryable();
        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);

        return View(await query.OrderByDescending(c => c.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> Update(int id)
    {
        var complaint = await _context.Complaints
            .Include(c => c.Category)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (complaint == null) return NotFound();
        return View(complaint);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, ComplaintStatus status, string? remark)
    {
        var complaint = await _context.Complaints.FindAsync(id);
        if (complaint == null) return NotFound();

        complaint.Status = status;
        if (status == ComplaintStatus.Assigned)
            complaint.AssignedOfficerId = _userManager.GetUserId(User);

        _context.ComplaintUpdates.Add(new ComplaintUpdate
        {
            ComplaintId = id,
            Status = status,
            Remark = remark,
            UpdatedById = _userManager.GetUserId(User)
        });

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}