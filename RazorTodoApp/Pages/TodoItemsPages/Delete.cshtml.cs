using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorTodoApp.Models;
using RazorTodoApp.Data;

namespace RazorTodoApp.Pages.TodoItemsPages;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;

    public DeleteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var todoitems = await _context.TodoItems.FindAsync(id);
        if (todoitems != null)
        {
            TodoItems = todoitems;
            _context.TodoItems.Remove(TodoItems);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
