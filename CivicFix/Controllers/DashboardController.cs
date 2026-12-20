using CivicFix.Data;
using CivicFix.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CivicFix.Controllers;

[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Total = await _context.Complaints.CountAsync();
        ViewBag.Pending = await _context.Complaints.CountAsync(c => c.Status == ComplaintStatus.Pending);
        ViewBag.InProgress = await _context.Complaints.CountAsync(c => c.Status == ComplaintStatus.Assigned || c.Status == ComplaintStatus.InProgress);
        ViewBag.Resolved = await _context.Complaints.CountAsync(c => c.Status == ComplaintStatus.Resolved);

        var byCategory = await _context.Complaints
            .Include(c => c.Category)
            .GroupBy(c => c.Category!.Name)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .ToListAsync();

        ViewBag.CatLabels = byCategory.Select(x => x.Name).ToList();
        ViewBag.CatCounts = byCategory.Select(x => x.Count).ToList();
        return View();
    }
}