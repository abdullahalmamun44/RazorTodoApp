using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorTodoApp.Data; // Required for AppDbContext
using RazorTodoApp.Models; // Required for the User model

namespace RazorTodoApp.Pages
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _context;

        // Constructor to inject the database
        public LoginModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // Check the database for the user
            var user = _context.Users.FirstOrDefault(u => u.Username == Username && u.Password == Password);

            if (user != null)
            {
                // Save user to session
                HttpContext.Session.SetString("User", user.Username);
                return RedirectToPage("/Index");
            }

            ErrorMessage = "Invalid username or password.";
            return Page();
        }
    }
}