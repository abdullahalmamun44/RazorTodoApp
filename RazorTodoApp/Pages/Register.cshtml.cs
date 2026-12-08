using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorTodoApp.Data;
using RazorTodoApp.Models;

namespace RazorTodoApp.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _context;

        public RegisterModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Password { get; set; }
        public string ErrorMessage { get; set; }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            // Check if user already exists
            if (_context.Users.Any(u => u.Username == Username))
            {
                ErrorMessage = "Username already taken.";
                return Page();
            }

            // Create new user
            var newUser = new User
            {
                Username = Username,
                Password = Password // In a real app, you MUST hash this password!
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            // Automatically log them in
            HttpContext.Session.SetString("User", Username);
            return RedirectToPage("/Index");
        }
    }
}