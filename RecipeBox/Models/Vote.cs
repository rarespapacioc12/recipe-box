using System.ComponentModel.DataAnnotations;
namespace RecipeBox.Models
{
    public class Vote
    {
        [Key]
        public int Id { get; set; }

        public int RecipeId { get; set; }
        public virtual Recipe? Recipe { get; set; }
        
        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser? User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
    }
}
