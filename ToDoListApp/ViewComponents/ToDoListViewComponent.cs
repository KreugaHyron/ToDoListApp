using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApp.Data;

namespace TodoListApp.ViewComponents
{
    public class TodoListViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public TodoListViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(string filter = "all")
        {
            var query = _context.TodoItems.AsQueryable();

            query = filter switch
            {
                "completed" => query.Where(t => t.IsCompleted),
                "active" => query.Where(t => !t.IsCompleted),
                _ => query
            };

            var items = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();

            return View(items);
        }
    }
}