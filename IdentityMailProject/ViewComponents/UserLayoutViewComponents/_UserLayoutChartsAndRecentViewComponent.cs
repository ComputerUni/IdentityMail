using IdentityMailProject.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutChartsAndRecentViewComponent(AppDbContext _context) : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var values = _context.UserMessages.Include(x => x.Sender).OrderByDescending(x => x.SendDate).Take(4).ToList();
            return View(values);
        }
    }
}
