using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutTrashMailListViewComponent(AppDbContext _context, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            var isReadStr = HttpContext.Request.Query["isRead"].ToString();

            bool? isRead = string.IsNullOrEmpty(isReadStr) ? null : bool.Parse(isReadStr);

            var search = HttpContext.Request.Query["search"].ToString();

            var sortOrder = HttpContext.Request.Query["sortOrder"].ToString();

            DateTime? startDate = DateTime.TryParse(HttpContext.Request.Query["startDate"], out DateTime sDate) ? sDate : null;

            DateTime? endDate = DateTime.TryParse(HttpContext.Request.Query["endDate"], out DateTime eDate) ? eDate : null;

            var page = int.TryParse(HttpContext.Request.Query["page"], out int p) ? p : 1;

            var trash = await _context.UserMessages.Include(x => x.Sender).Include(x => x.Receiver).Where(x => (x.ReceiverId == user.Id && x.ReceiverDeleted == true || x.SenderId == user.Id && x.SenderDeleted == true) && !x.IsHidden).ToListAsync();

            trash = sortOrder == "asc" ? trash.OrderBy(x => x.SendDate).ToList() : trash.OrderByDescending(x => x.SendDate).ToList();

            if (!string.IsNullOrEmpty(search))
            {
                trash = trash.Where(x => x.Subject.Contains(search) || x.Sender.FirstName.Contains(search) || x.Sender.LastName.Contains(search)).ToList();
            }

            if (isRead.HasValue)
            {
                trash = trash.Where(x => x.IsRead == isRead.Value).ToList();
            }

            if (startDate.HasValue)
            {
                trash = trash.Where(x => x.SendDate >= startDate).ToList();
            }

            if (endDate.HasValue)
            {
                trash = trash.Where(x => x.SendDate <= endDate).ToList();
            }

            return View(trash.ToPagedList(page,8));
        }
    }
}
