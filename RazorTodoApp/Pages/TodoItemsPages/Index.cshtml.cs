using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorTodoApp.Models;
using RazorTodoApp.Data;

namespace RazorTodoApp.Pages.TodoItemsPages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public IList<TodoItems> TodoItems { get; set; } = default!;

    public async Task OnGetAsync()
    {
        TodoItems = await _context.TodoItems.ToListAsync();
    }
}
