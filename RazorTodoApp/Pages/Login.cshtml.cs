using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorTodoApp.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Password { get; set; }
        public string ErrorMessage { get; set; }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            // Fake Login: Any username with password "123"
            if (Password == "123")
            {
                HttpContext.Session.SetString("User", Username);
                return RedirectToPage("/Index");
            }
            ErrorMessage = "Invalid password. (Hint: use 123)";
            return Page();
        }
    }
}