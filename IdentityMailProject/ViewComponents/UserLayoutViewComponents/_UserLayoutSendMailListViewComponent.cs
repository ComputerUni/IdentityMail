using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutSendMailListViewComponent(AppDbContext _context, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var receiveMail = await _context.UserMessages.Include(x => x.Receiver).Include(x => x.Category).Where(x => x.SenderId == user.Id && x.SenderDeleted == false && x.ParentMessageId == null).ToListAsync();
            return View(receiveMail);
        }
    }
}
