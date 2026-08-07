using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutTrashMailListViewComponent(AppDbContext _context, UserManager<AppUser> _userManager) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            var trash = await _context.UserMessages.Include(x => x.Sender).Include(x => x.Receiver).Where(x => (x.ReceiverId == user.Id && x.ReceiverDeleted == true || x.SenderId == user.Id && x.SenderDeleted == true)).ToListAsync();

            return View(trash);
        }
    }
}
