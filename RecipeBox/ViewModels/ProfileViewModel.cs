using System.ComponentModel.DataAnnotations;
using RecipeBox.Models;

namespace RecipeBox.ViewModels
{
    public class ProfileViewModel
    {
        [Display(Name = "Prenume")]
        public string? FirstName { get; set; }

        [Display(Name = "Nume")]
        public string? LastName { get; set; }

        [Display(Name = "Username")]
        [MaxLength(30, ErrorMessage = "Username-ul nu poate depăși 30 de caractere.")]
        [MinLength(3, ErrorMessage = "Username-ul trebuie să aibă cel puțin 3 caractere.")]
        public string? DisplayName { get; set; }

        public string ActiveTab { get; set; } = "recipes";
        public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
        public ICollection<Collection> Collections { get; set; } = new List<Collection>();

        [Display(Name = "Descriere")]
        [MaxLength(1000, ErrorMessage = "Descrierea nu poate depăși 1000 de caractere")]
        [MinLength(10, ErrorMessage = "Descrierea trebuie să aibă mai mult de 10 de caractere")]
        public string? Bio { get; set; }

        public string? AvatarPath { get; set; }
        public IFormFile? AvatarFile { get; set; }
    }
}
