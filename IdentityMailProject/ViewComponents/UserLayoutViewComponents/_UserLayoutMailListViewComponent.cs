using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutMailListViewComponent(AppDbContext _context, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var values = await _context.UserMessages.Include(x => x.Sender).Include(x => x.Category).Where(x => x.ReceiverId == user.Id && x.ReceiverDeleted == false && x.ParentMessageId == null).ToListAsync();
            return View(values);
        }
    }
}
