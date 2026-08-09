using IdentityMailProject.Context;
using IdentityMailProject.DTOs.AdminDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMailProject.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutTopSendersViewComponent(AppDbContext _context) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var topSender = await _context.UserMessages.Include(x => x.Sender).GroupBy(x => new
            {
                x.SenderId,
                x.Sender.FirstName,
                x.Sender.LastName,
                x.Sender.UserName,
                x.Sender.ProfileImageUrl
            }).Select(g => new TopSenderDto
            {
                Name = g.Key.FirstName + " " + g.Key.LastName,
                UserName = g.Key.UserName,
                ProfileImageUrl = g.Key.ProfileImageUrl,
                MessageCount = g.Count()
            }).OrderByDescending(x => x.MessageCount).Take(4).ToListAsync();


            return View(topSender);
        }
    }
}
