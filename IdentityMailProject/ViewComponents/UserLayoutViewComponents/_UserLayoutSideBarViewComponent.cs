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

            var messageCounts = await _context.UserMessages.Include(x => x.Sender).Where(x => x.ReceiverId == user.Id && x.ReceiverDeleted == false && x.ParentMessageId == null && !x.IsHidden).CountAsync();
            var sendMessageCounts = await _context.UserMessages.Include(x => x.Receiver).Where(x => x.SenderId == user.Id && x.SenderDeleted == false && x.IsDraft == false && x.ParentMessageId == null && !x.IsHidden).CountAsync();
            var importantMessageCounts = await _context.UserMessages.Include(x => x.Sender).Where(x => x.ReceiverId == user.Id && x.IsImportant == true && x.ReceiverDeleted == false && x.ParentMessageId == null && !x.IsHidden).CountAsync();
            var draftMessageCounts = await _context.UserMessages.Include(x => x.Receiver).Where(x => x.SenderId == user.Id && x.IsDraft == true && !x.IsHidden).CountAsync();
            var trashMessageCounts = await _context.UserMessages.Include(x => x.Receiver).Where(x => (x.SenderId == user.Id && x.SenderDeleted == true || x.ReceiverId == user.Id && x.ReceiverDeleted == true) && !x.IsHidden).CountAsync();
            var categoriesCount = await _context.Categories.Where(x => x.UserId == user.Id.ToString()).CountAsync();

            ViewBag.messageCounts = messageCounts;
            ViewBag.sendMessageCounts = sendMessageCounts;
            ViewBag.importantMessageCounts = importantMessageCounts;
            ViewBag.draftMessageCounts = draftMessageCounts;
            ViewBag.trashMessageCounts = trashMessageCounts;
            ViewBag.categoriesCount = categoriesCount;

            return View();
        }
    }
}
