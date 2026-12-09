using Microsoft.AspNetCore.Identity;

namespace RecipeBox.Models;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>(); 
}