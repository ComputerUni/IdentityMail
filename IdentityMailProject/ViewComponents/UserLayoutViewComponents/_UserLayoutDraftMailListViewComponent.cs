using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutDraftMailListViewComponent(AppDbContext _context, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var sortOrder = HttpContext.Request.Query["sortOrder"].ToString();

            var page = int.TryParse(HttpContext.Request.Query["page"], out int p) ? p : 1;

            var search = HttpContext.Request.Query["search"].ToString();

            int? categoryId = int.TryParse(HttpContext.Request.Query["categoryId"], out int cId) ? cId : null;

            DateTime? startDate = DateTime.TryParse(HttpContext.Request.Query["startDate"], out DateTime sDate) ? sDate : null;

            DateTime? endDate = DateTime.TryParse(HttpContext.Request.Query["endDate"], out DateTime eDate) ? eDate : null;

            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            if(user == null)
            {
                return Content("Böyle bir kullanıcı bulunamadı");
            }

            var draftMessages = await _context.UserMessages.Include(x => x.Receiver).Where(x => x.SenderId == user.Id && x.IsDraft == true).ToListAsync();

            draftMessages = sortOrder == "asc" ? draftMessages.OrderBy(x => x.SendDate).ToList() : draftMessages.OrderByDescending(x => x.SendDate).ToList();

            if (!string.IsNullOrEmpty(search))
            {
                draftMessages = draftMessages.Where(x => x.Subject.Contains(search) || x.Receiver.FirstName.Contains(search) || x.Receiver.LastName.Contains(search)).ToList();
            }

            if (categoryId.HasValue)
            {
                draftMessages = draftMessages.Where(x => x.CategoryId == categoryId).ToList();
            }

            if (startDate.HasValue)
            {
                draftMessages = draftMessages.Where(x => x.SendDate >= startDate).ToList();
            }

            if (endDate.HasValue)
            {
                draftMessages = draftMessages.Where(x => x.SendDate <= endDate).ToList();
            }

            ViewBag.searchCategories = await _context.Categories.Where(x => x.UserId == user.Id.ToString()).ToListAsync();


            return View(draftMessages.ToPagedList(page, 8));
        }
    }
}
