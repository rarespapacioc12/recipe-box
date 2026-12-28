namespace RecipeBox.Models
{
    public class CollectionRecipe
    {
        public int CollectionId { get; set; }

        public int RecipeId { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.Now;

        public virtual Collection? Collection { get; set; }

        public virtual Recipe? Recipe { get; set; }
    }
}
