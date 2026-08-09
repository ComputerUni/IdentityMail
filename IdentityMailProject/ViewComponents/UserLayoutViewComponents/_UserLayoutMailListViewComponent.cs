using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutMailListViewComponent(AppDbContext _context, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var isReadStr = HttpContext.Request.Query["isRead"].ToString();
            bool? isRead = string.IsNullOrEmpty(isReadStr) ? null : bool.Parse(isReadStr);

            var isImportantStr = HttpContext.Request.Query["isImportant"].ToString();
            bool? isImportant = string.IsNullOrEmpty(isImportantStr) ? null : bool.Parse(isImportantStr);

            var sortOrder = HttpContext.Request.Query["sortOrder"].ToString();

            var search = HttpContext.Request.Query["search"].ToString();

            int? categoryId = int.TryParse(HttpContext.Request.Query["categoryId"], out int cId) ? cId : null;

            DateTime? startDate = DateTime.TryParse(HttpContext.Request.Query["startDate"], out DateTime sDate) ? sDate : null;

            DateTime? endDate = DateTime.TryParse(HttpContext.Request.Query["endDate"], out DateTime eDate) ? eDate : null;


            var page = int.TryParse(HttpContext.Request.Query["page"], out int p) ? p : 1;

            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messages = await _context.UserMessages.Include(x => x.Sender).Include(x => x.Category).Where(x => x.ReceiverId == user.Id && x.ReceiverDeleted == false && x.ParentMessageId == null && !x.IsHidden).ToListAsync();

            if (isRead.HasValue)
            {
                messages = messages.Where(x => x.IsRead == isRead.Value).ToList();
            }

            if (isImportant.HasValue)
            {
                messages = messages.Where(x => x.IsImportant == isImportant.Value).ToList();
            }

            messages = sortOrder == "asc" ? messages.OrderBy(x => x.SendDate).ToList() : messages.OrderByDescending(x => x.SendDate).ToList();

            if(!string.IsNullOrEmpty(search))
            {
                messages = messages.Where(x => x.Subject.Contains(search) || x.Sender.FirstName.Contains(search) || x.Sender.LastName.Contains(search)).ToList();
            }

            if(categoryId.HasValue)
            {
                messages = messages.Where(x => x.CategoryId == categoryId).ToList();
            }

            if(startDate.HasValue)
            {
                messages = messages.Where(x => x.SendDate >= startDate).ToList();
            }

            if(endDate.HasValue)
            {
                messages = messages.Where(x => x.SendDate <= endDate).ToList();
            }

          

            ViewBag.importantCount = messages.Where(x => x.IsImportant == true).Count();

            return View(messages.ToPagedList(page,8));
        }
    }
}
