using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorTodoApp.Models;
using RazorTodoApp.Data;

namespace RazorTodoApp.Pages.TodoItemsPages;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;
    public DetailsModel(AppDbContext context)
    {
        _context = context;
    }

    public TodoItems TodoItems { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var todoitems = await _context.TodoItems.FirstOrDefaultAsync(m => m.Id == id);
        if (todoitems is null)
        {
            return NotFound();
        }
        else
        {
            TodoItems = todoitems;
        }

        return Page();
    }
}
