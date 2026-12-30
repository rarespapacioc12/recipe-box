using RecipeBox.Models;

namespace RecipeBox.Services
{
    public class RecipeSearchService : IRecipeSearchService
    {
        public IQueryable<Recipe> Search(IQueryable<Recipe> recipes, string? searchTerm)
        {
            if(string.IsNullOrWhiteSpace(searchTerm))
            {
                return recipes;
            }

            string normTerm = searchTerm.Trim().ToLower();

            return recipes.Where(r =>
                (r.Title != null && r.Title.ToLower().Contains(normTerm)) ||
                (r.Description != null && r.Description.ToLower().Contains(normTerm)) ||
                (r.Category != null && r.Category.Name.ToLower().Contains(normTerm)) ||
                r.Ingredients.Any(i => i.Text != null && i.Text.ToLower().Contains(normTerm)));

        }
    }
}
