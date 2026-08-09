using IdentityMailProject.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityMailProject.Controllers
{
    [Authorize]
    public class ImportantMailController(AppDbContext _context) : Controller
    {

        [HttpGet]
        public async Task<IActionResult> ImportantMail()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ImportantMail(int id)
        {
            var message = await _context.UserMessages.FindAsync(id);
            if (message == null) return NotFound();

            message.IsImportant = !message.IsImportant;
            _context.UserMessages.Update(message);
            await _context.SaveChangesAsync();

            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }

            return RedirectToAction("MailList");
        }
    }
}
