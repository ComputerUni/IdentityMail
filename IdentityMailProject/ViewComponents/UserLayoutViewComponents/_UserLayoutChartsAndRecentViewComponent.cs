using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using IdentityMailProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutChartsAndRecentViewComponent(AppDbContext _context, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            var receiveMail = await _context.UserMessages.Include(x => x.Receiver).Where(x => x.SenderId == user.Id).Take(3).ToListAsync();

            var days = Enumerable.Range(0, 7).Select(i => DateTime.Today.AddDays(-6 + i)).ToList();

            var sentCounts = days.Select(day => _context.UserMessages.Count(m => m.SenderId == user.Id && m.SendDate.Date == day.Date && !m.IsHidden)).ToList();

            var model = new ChartsAndRecentViewModel
            {
                RecentMessages = receiveMail,
                SentCounts = sentCounts,
                DayLabels = days.Select(d => d.ToString("ddd")).ToList()
            };

            return View(model);
        }
    }
}
