using Microsoft.AspNetCore.Mvc;

namespace IdentityMailProject.ViewComponents.UserLayoutViewComponents
{
    public class _UserLayoutNewMessageHeaderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
