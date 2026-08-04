using Microsoft.AspNetCore.Mvc;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutMainContentViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
