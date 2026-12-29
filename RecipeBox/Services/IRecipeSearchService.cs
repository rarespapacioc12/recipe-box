using RecipeBox.Models;

namespace RecipeBox.Services
{
    public interface IRecipeSearchService
    {
        IQueryable<Recipe> Search(IQueryable<Recipe> recipes, string? searchTerm);
    }
}
