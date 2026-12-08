using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorTodoApp.Models;
using RazorTodoApp.Data;

namespace RazorTodoApp.Pages.TodoItemPages;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;

    public DeleteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public TodoItems TodoItem { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var todoitem = await _context.TodoItems.FirstOrDefaultAsync(m => m.Id == id);
        if (todoitem is null)
        {
            return NotFound();
        }
        else
        {
            TodoItem = todoitem;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var todoitem = await _context.TodoItems.FindAsync(id);
        if (todoitem != null)
        {
            TodoItem = todoitem;
            _context.TodoItems.Remove(TodoItem);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
