using System.ComponentModel.DataAnnotations;
namespace RecipeBox.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Conținutul comentariului nu poate fi gol")]
        [StringLength(500, ErrorMessage = "Comentariul trebuie să aibă mai puțin de 500 de caractere")]
        public string Content {  get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public int RecipeId { get; set; }

        public string? UserId { get; set; }

        public virtual ApplicationUser? User {  get; set; }

        public virtual Recipe? Recipe { get; set; }

    }
}
