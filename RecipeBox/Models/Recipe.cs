using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RecipeBox.Models;

public class Recipe
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Titlul este obligatoriu")]
    [StringLength(100, ErrorMessage = "Titlul nu poate avea mai mult de 100 de caractere")]
    [MinLength(3, ErrorMessage = "Titlul trebuie să aibă cel puțin 3 caractere")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descrierea este obligatorie")]
    [StringLength(1000, ErrorMessage = "Descrierea nu poate avea mai mult de 1000 de caractere")]
    [MinLength(10, ErrorMessage = "Descrierea trebuie să aibă cel puțin 10 caractere")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Timpul de preparare este obligatoriu")]
    [Range(1, 1440, ErrorMessage = "Timpul trebuie să fie între 1 și 1440 de minute")]
    public int? PrepTimeMinutes { get; set; }

    [Required(ErrorMessage = "Numărul de porții este obligatoriu")]
    [Range(1, 100, ErrorMessage = "Numărul de porții trebuie să fie între 1 și 100")]
    public int? Servings { get; set; }

    public DateTime CreatedAt { get; set; }

    [Required(ErrorMessage = "Categoria este obligatorie")]
    public int? CategoryId { get; set; }
    public virtual Category? Category { get; set; }

    public string? UserId { get; set; }
    public virtual ApplicationUser? User { get; set; }

    public virtual ICollection<Ingredient> Ingredients { get; set; } =
        new List<Ingredient>();
    public virtual ICollection<RecipeTag> RecipeTags { get; set; } =
        new List<RecipeTag>();
    public virtual ICollection<Media> MediaItems { get; set; } =
        new List<Media>();
    public virtual ICollection<Comment>? Comments { get; set; } =
        new List<Comment>();

    public virtual ICollection<Vote> Votes { get; set; } = 
        new List<Vote>();

    public virtual ICollection<CollectionRecipe> CollectionRecipes { get; set; } =
        new List<CollectionRecipe>();

    [NotMapped]
    public IEnumerable<SelectListItem> Categ { get; set; } =
        Enumerable.Empty<SelectListItem>();
}