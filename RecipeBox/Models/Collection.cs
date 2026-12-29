using System.ComponentModel.DataAnnotations;
namespace RecipeBox.Models
{
    public class Collection
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele colecției este obligatoriu!")]
        [StringLength(100, ErrorMessage = "Numele colecției poate avea maximum 100 de caractere")]
        [MinLength(3, ErrorMessage = "Numele colecției trebuie să aibă minimum 3 caractere")]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "Descrierea nu poate avea mai mult de 500 de caractere")]
        public string? Description {  get; set; }

        public bool IsPublic { get; set; } = false;

        public DateTime CreatedAt {  get; set; } = DateTime.Now;

        public string? UserId { get; set; }

        public virtual ApplicationUser? User {  get; set; }

        public virtual ICollection<CollectionRecipe> CollectionRecipes { get; set; } =
            new List<CollectionRecipe>();
    }
}
