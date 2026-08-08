using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutMetricsViewComponent(AppDbContext _context, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var today = DateTime.Today;
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var unreadMessages = await _context.UserMessages.Where(x => x.ReceiverId == user.Id && !x.IsRead && x.IsDraft == false && x.ParentMessageId == null).CountAsync();
            var todaySendMessages = await _context.UserMessages.Where(x => x.SenderId == user.Id && x.SendDate.Date == today && x.IsDraft == false && x.ParentMessageId == null).CountAsync();
            var contactPeople = await _context.UserMessages.Where(x => x.SenderId == user.Id || x.ReceiverId == user.Id && x.IsDraft == false).Select(x => x.SenderId == user.Id ? x.ReceiverId : x.SenderId).Distinct().CountAsync();
            var lastMessage = await _context.UserMessages.Include(x => x.Receiver).Where(x => x.SenderId == user.Id && x.IsDraft == false).OrderByDescending(x => x.SendDate).FirstOrDefaultAsync(); 

            ViewBag.unreadMessages = unreadMessages;
            ViewBag.todaySendMessages = todaySendMessages;
            ViewBag.contactPeople = contactPeople;
            ViewBag.lastMessage = lastMessage;

            return View();
        }
    }
}
