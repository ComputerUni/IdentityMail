using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutImportantMailList(AppDbContext _context, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var sortOrder = HttpContext.Request.Query["sortOrder"].ToString();
            var page = int.TryParse(HttpContext.Request.Query["page"], out int p) ? p : 1;

            var search = HttpContext.Request.Query["search"].ToString();

            DateTime? startDate = DateTime.TryParse(HttpContext.Request.Query["startDate"], out DateTime sDate) ? sDate : null;

            DateTime? endDate = DateTime.TryParse(HttpContext.Request.Query["endDate"], out DateTime eDate) ? eDate : null;

            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messages = await _context.UserMessages.Include(x => x.Sender).Where(x => x.ReceiverId == user.Id && x.IsImportant == true && x.ReceiverDeleted == false && !x.IsHidden).OrderByDescending(x => x.SendDate).ToListAsync();

            messages = sortOrder == "asc" ? messages.OrderBy(x => x.SendDate).ToList() : messages.OrderByDescending(x => x.SendDate).ToList();

            if (!string.IsNullOrEmpty(search))
            {
                messages = messages.Where(x => x.Subject.Contains(search) || x.Sender.FirstName.Contains(search) || x.Sender.LastName.Contains(search)).ToList();
            }

            if (startDate.HasValue)
            {
                messages = messages.Where(x => x.SendDate >= startDate).ToList();
            }

            if (endDate.HasValue)
            {
                messages = messages.Where(x => x.SendDate <= endDate).ToList();
            }

            return View(messages.ToPagedList(page,8));
        }
    }
}
