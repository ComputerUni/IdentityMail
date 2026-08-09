using IdentityMailProject.Context;
using IdentityMailProject.DTOs.AdminDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMailProject.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutCategoryStatsViewComponent(AppDbContext _context) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var totalMessages = await _context.UserMessages.Where(x => x.CategoryId != null).CountAsync();

            var topCategories = await _context.UserMessages.Where(x => x.CategoryId != null)
                .GroupBy(x => new { x.CategoryId, x.Category.Name })
                .Select(g => new TopCategoryDto
                {
                    Name = g.Key.Name,
                    MailCount = g.Count(),
                    Percentage = Math.Round((double)g.Count() / totalMessages * 100, 1)
                })
                .OrderByDescending(x => x.MailCount).Take(4).ToListAsync();

            return View(topCategories);
        }
    }
}
