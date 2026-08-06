using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutSideBarViewComponent(AppDbContext _context, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            if(user == null)
            {
                return Content("Kullanıcı Bulunamadı");
            }

            var messageCounts = await _context.UserMessages.Include(x => x.Sender).Where(x => x.ReceiverId == user.Id).CountAsync();
            var semdMessageCounts = await _context.UserMessages.Include(x => x.Receiver).Where(x => x.SenderId == user.Id).CountAsync();
            var importantMessageCounts = await _context.UserMessages.Include(x => x.Sender).Where(x => x.ReceiverId == user.Id && x.IsImportant == true).CountAsync();
            var draftMessageCounts = await _context.UserMessages.Include(x => x.Receiver).Where(x => x.SenderId == user.Id && x.IsDraft == true).CountAsync();
            ViewBag.messageCounts = messageCounts;
            ViewBag.sendMessageCounts = semdMessageCounts;
            ViewBag.importantMessageCounts = importantMessageCounts;
            ViewBag.draftMessageCounts = draftMessageCounts;

            return View();
        }
    }
}
