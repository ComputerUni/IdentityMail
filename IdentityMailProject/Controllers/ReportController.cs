using AutoMapper;
using IdentityMailProject.Context;
using IdentityMailProject.DTOs.ReportDtos;
using IdentityMailProject.Entities;
using IdentityMailProject.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace IdentityMailProject.Controllers
{
    [Authorize]
    public class ReportController(UserManager<AppUser> _userManager, IMapper _mapper, AppDbContext _context) : Controller
    {
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(CreateReportDto createReportDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            var report = _mapper.Map<Report>(createReportDto);
            report.ReportedByUserId = user.Id;
            report.Status = ReportStatus.Beklemede;
            report.CreatedAt = DateTime.Now;

            await _context.Reports.AddAsync(report);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Message");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var report = await _context.Reports.Include(r => r.Message).FirstOrDefaultAsync(x => x.Id == id);
            if (report == null) return NotFound();
            report.Status = ReportStatus.Onaylandi;
            report.Message.IsHidden = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Reports", "Admin");

        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(int id)
        {
            var report = await _context.Reports.Include(r => r.Message).FirstOrDefaultAsync(x => x.Id == id);
            if (report == null) return NotFound();
            report.Status = ReportStatus.Reddedildi;
            report.Message.IsHidden = false;
            await _context.SaveChangesAsync();
            return RedirectToAction("Reports", "Admin");

        }
    }
}
