using Microsoft.AspNetCore.Mvc;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutMailDetailViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
