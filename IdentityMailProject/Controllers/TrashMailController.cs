using IdentityMailProject.Context;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IdentityMailProject.Controllers
{
    [Authorize]
    public class TrashMailController(AppDbContext _context, UserManager<AppUser> _userManager) : Controller
    {
        public async Task<IActionResult> Index()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> DeleteMail(int id)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var message = await _context.UserMessages.FindAsync(id);
            if (message == null) return NotFound();

            if(message.SenderId == user.Id)
            {
                message.SenderDeleted = true;
            }
            else
            {
                message.ReceiverDeleted = true;
            }

            await _context.SaveChangesAsync();
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public async Task<IActionResult> RestoreMail(int id)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var message = await _context.UserMessages.FindAsync(id);
            if (message == null) return NotFound();

            if (message.SenderId == user.Id)
            {
                message.SenderDeleted = false;
            }
            else
            {
                message.ReceiverDeleted = false;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
