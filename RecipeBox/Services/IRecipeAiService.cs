namespace RecipeBox.Services
{
    public class RecipeSubstitution
    {
        public string Ingredient { get; set; } = string.Empty;
        public string Replacement { get; set; } = string.Empty;
    }
    public class RecipeAnalysisResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }

        public int? CaloriesPerServing { get; set; }

        public string Difficulty { get; set; } = "Medie";
        public string? EstimatedTime { get; set; }
        public List<string> DietaryTags {  get; set; } = new();
        public List<string> Allergens { get; set; } = new();
        public List<RecipeSubstitution> Substitutions { get; set; } = new();
        public List<string> Tips { get; set; } = new();

    }

    public interface IRecipeAiService
    {
        Task<RecipeAnalysisResult> AnalyzeRecipeAsync(
            string title,
            string? ingredients,
            string? instructions = null,
            int? servings = null,
            CancellationToken cancellationToken = default);
    }
}
