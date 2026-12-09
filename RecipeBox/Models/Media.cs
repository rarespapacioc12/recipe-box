using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public enum MediaType
{
    Text = 0,
    Image = 1,
    Video = 2,
    Embed = 3
}

public class Media
{
    [Key]
    public int Id { get; set; }

    public MediaType Type { get; set; }

    [Required(ErrorMessage = "Conținutul este obligatoriu")]
    public string PathOrUrl { get; set; } = string.Empty;

    public int RecipeId { get; set; }
    public virtual Recipe? Recipe { get; set; }
}