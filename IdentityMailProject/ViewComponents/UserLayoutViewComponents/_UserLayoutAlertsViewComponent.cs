using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using IdentityMailProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutAlertsViewComponent(AppDbContext _context, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            int parsedUserId = Convert.ToInt32(userId);

            if(userId == null)
            {
                return Content("Kullanıcı bulunamadı");
            }

            var receivedMessages = await _context.UserMessages.Include(x => x.Sender).Where(x => x.ReceiverId == parsedUserId).OrderByDescending(x => x.SendDate).Take(2).ToListAsync();
            var sentMessages = await _context.UserMessages.Include(x => x.Receiver).Where(x => x.SenderId == parsedUserId).OrderByDescending(x => x.SendDate).Take(2).ToListAsync();

            var model = new UserDashboardMessagesViewModel
            {
                ReceiveMessages = receivedMessages,
                SentMessages = sentMessages
            };


            return View(model);
        }
    }
}
