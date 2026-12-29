using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
    public virtual ICollection<Comment>? Comments { get; set; } = new List<Comment>();


    [MaxLength(1000, ErrorMessage = "Descrierea nu poate depăși 1000 de caractere")]
    [MinLength(50, ErrorMessage = "Descrierea trebuie să aibă mai mult de 50 de caractere")]
    public string? Bio {  get; set; }

    public string? AvatarPath { get; set; }

    public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();

    public virtual ICollection<Collection> Collections { get; set; } =
        new List<Collection>();
}