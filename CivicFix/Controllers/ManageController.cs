using CivicFix.Data;
using CivicFix.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        if (User.IsInRole("Officer") && !User.IsInRole("Admin"))
        {
            var myId = _userManager.GetUserId(User);
            query = query.Where(c => c.AssignedOfficerId == myId);
        }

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

        var officers = await _userManager.GetUsersInRoleAsync("Officer");
        ViewBag.Officers = new SelectList(officers, "Id", "Email", complaint.AssignedOfficerId);
       
        ViewBag.Updates = await _context.ComplaintUpdates
          .Where(u => u.ComplaintId == id)
          .OrderByDescending(u => u.UpdatedAt)
          .ToListAsync();
       
        return View(complaint);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, ComplaintStatus status, string? remark, string? officerId)
    {
        var complaint = await _context.Complaints.FindAsync(id);
        if (complaint == null) return NotFound();

        complaint.Status = status;

        if (User.IsInRole("Admin") && !string.IsNullOrEmpty(officerId))
            complaint.AssignedOfficerId = officerId;
        else if (status == ComplaintStatus.Assigned && string.IsNullOrEmpty(complaint.AssignedOfficerId))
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