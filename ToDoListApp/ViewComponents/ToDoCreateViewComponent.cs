using Microsoft.AspNetCore.Mvc;

namespace TodoListApp.ViewComponents
{
    public class TodoCreateViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}