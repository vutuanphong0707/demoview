using Microsoft.AspNetCore.Mvc;

namespace ProductLayoutMVC.ViewComponents
{
    public class HotProductViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}