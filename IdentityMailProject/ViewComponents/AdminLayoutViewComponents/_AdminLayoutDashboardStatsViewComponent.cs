using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMailProject.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutDashboardStatsViewComponent(UserManager<AppUser> _userManager, AppDbContext _context) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var today = DateTime.Today;
            var users = await _context.Users.CountAsync();
            var activeUsers = await _context.Users.Where(u => u.LockoutEnd == null || u.LockoutEnd < DateTimeOffset.Now).CountAsync();
            var totalMail = await _context.UserMessages.CountAsync();
            var todayMail = await _context.UserMessages.Where(x => x.SendDate.Date == today).CountAsync();
            var unreadMail = await _context.UserMessages.Where(x => x.IsRead == false).CountAsync();
            var trashMail = await _context.UserMessages.Where(x => x.SenderDeleted || x.ReceiverDeleted).CountAsync();
            var reportCount = await _context.Reports.CountAsync();
            var topReporter = await _context.Reports.GroupBy(r => r.ReportedByUserId).OrderByDescending(g => g.Count()).Select(g => g.First().ReportedByUser.FirstName + " " + g.First().ReportedByUser.LastName).FirstOrDefaultAsync();

            ViewBag.users = users;
            ViewBag.activeUsers = activeUsers;
            ViewBag.totalMail = totalMail;
            ViewBag.todayMail = todayMail;
            ViewBag.unreadMail = unreadMail;
            ViewBag.trashMail = trashMail;
            ViewBag.reportCount = reportCount;
            ViewBag.topReporter = topReporter ?? "Yok";

            return View();
        }
    }
}
