using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Models;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    [MinLength(3, ErrorMessage = "Username-ul trebuie să aibă cel puțin 3 caractere.")]
    [MaxLength(30, ErrorMessage = "Username-ul nu poate depăși 30 de caractere.")]
    public string? DisplayName { get; set; }

    public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
    public virtual ICollection<Comment>? Comments { get; set; } = new List<Comment>();


    [MaxLength(1000, ErrorMessage = "Descrierea nu poate depăși 1000 de caractere")]
    [MinLength(10, ErrorMessage = "Descrierea trebuie să aibă mai mult de 10 de caractere")]
    public string? Bio {  get; set; }

    public string? AvatarPath { get; set; }

    public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();

    public virtual ICollection<Collection> Collections { get; set; } =
        new List<Collection>();
}