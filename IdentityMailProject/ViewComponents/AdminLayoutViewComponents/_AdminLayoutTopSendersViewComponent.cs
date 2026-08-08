using Microsoft.AspNetCore.Mvc;

namespace IdentityMailProject.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutTopSendersViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
