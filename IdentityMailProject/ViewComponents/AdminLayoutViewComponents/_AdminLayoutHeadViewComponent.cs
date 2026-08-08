using Microsoft.AspNetCore.Mvc;

namespace IdentityMailProject.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutHeadViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
