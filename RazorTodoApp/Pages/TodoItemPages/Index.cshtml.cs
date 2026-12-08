using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorTodoApp.Models;
using RazorTodoApp.Data;

namespace RazorTodoApp.Pages.TodoItemPages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public IList<TodoItems> TodoItem { get; set; } = default!;

    public async Task OnGetAsync()
    {
        TodoItem = await _context.TodoItems.ToListAsync();
    }
}
