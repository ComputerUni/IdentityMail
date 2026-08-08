using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutWelcomeHeaderViewComponent(AppDbContext _context, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            var session = HttpContext.Session;

            if(session.GetString("HasWelcomed") == null)
            {
                session.SetString("HasWelcomed", "True");
                ViewBag.WelcomeText = "Hoş Geldiniz";
            }
            else
            {
                ViewBag.WelcomeText = "Tekrardan Hoş Geldiniz";
            }

            if(user.Id == null)
            {
                return Content("Kullanıcı bulunamadı");
            }

            var unreadCounts = await _context.UserMessages.Where(x => x.ReceiverId == user.Id && !x.IsRead && x.IsDraft == false && x.ParentMessageId == null).CountAsync();

            ViewBag.unreadCounts = unreadCounts;

            return View(user);
        }
    }
}
