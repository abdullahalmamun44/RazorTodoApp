using System.ComponentModel.DataAnnotations;

namespace RazorTodoApp.Models
{
    public class TodoItems
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public bool IsDone { get; set;  }
    }
}