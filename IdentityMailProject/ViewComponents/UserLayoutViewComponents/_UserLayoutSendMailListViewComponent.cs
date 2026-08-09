using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutSendMailListViewComponent(AppDbContext _context, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var sortOrder = HttpContext.Request.Query["sortOrder"].ToString();
            var page = int.TryParse(HttpContext.Request.Query["page"], out int p) ? p : 1;
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            var search = HttpContext.Request.Query["search"].ToString();

            int? categoryId = int.TryParse(HttpContext.Request.Query["categoryId"], out int cId) ? cId : null;

            DateTime? startDate = DateTime.TryParse(HttpContext.Request.Query["startDate"], out DateTime sDate) ? sDate : null;

            DateTime? endDate = DateTime.TryParse(HttpContext.Request.Query["endDate"], out DateTime eDate) ? eDate : null;

            var receiveMail = await _context.UserMessages.Include(x => x.Receiver).Include(x => x.Category).Where(x => x.SenderId == user.Id && x.SenderDeleted == false && x.ParentMessageId == null && !x.IsHidden).ToListAsync();

            receiveMail = sortOrder == "asc" ? receiveMail.OrderBy(x => x.SendDate).ToList() : receiveMail.OrderByDescending(x => x.SendDate).ToList();

            if (!string.IsNullOrEmpty(search))
            {
                receiveMail = receiveMail.Where(x => x.Subject.Contains(search) || x.Receiver.FirstName.Contains(search) || x.Receiver.LastName.Contains(search)).ToList();
            }

            if (categoryId.HasValue)
            {
                receiveMail = receiveMail.Where(x => x.CategoryId == categoryId).ToList();
            }

            if (startDate.HasValue)
            {
                receiveMail = receiveMail.Where(x => x.SendDate >= startDate).ToList();
            }

            if (endDate.HasValue)
            {
                receiveMail = receiveMail.Where(x => x.SendDate <= endDate).ToList();
            }

            ViewBag.searchCategories = await _context.Categories.Where(x => x.UserId == user.Id.ToString()).ToListAsync();

            return View(receiveMail.ToPagedList(page, 8));
        }
    }
}
