using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;

namespace RecipeBox.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
        {
            if (context.Roles.Any())
            {
                return;
            }

            context.Roles.AddRange(
                new IdentityRole { Id = "2c5e174e-3b0e-446f-86af-483d56fd7210", Name = "Admin", NormalizedName = "Admin".ToUpper() },
                new IdentityRole { Id = "2c5e174e-3b0e-446f-86af-483d56fd7211", Name = "User", NormalizedName = "User".ToUpper() }
            );

            var hasher = new PasswordHasher<ApplicationUser>();

            context.Users.AddRange(
                new ApplicationUser
                {
                    Id = "8e445865-a24d-4543-a6c6-9443d048cdb0",
                    UserName = "admin@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "ADMIN@TEST.COM",
                    Email = "admin@test.com",
                    NormalizedUserName = "ADMIN@TEST.COM",
                    FirstName = "Admin",
                    LastName = "RecipeBox",
                    PasswordHash = hasher.HashPassword(null!, "Admin1!")
                },
                new ApplicationUser
                {
                    Id = "8e445865-a24d-4543-a6c6-9443d048cdb1",
                    UserName = "ana@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "ANA@TEST.COM",
                    Email = "ana@test.com",
                    NormalizedUserName = "ANA@TEST.COM",
                    FirstName = "Ana",
                    LastName = "Popescu",
                    PasswordHash = hasher.HashPassword(null!, "User1!")
                },
                new ApplicationUser
                {
                    Id = "8e445865-a24d-4543-a6c6-9443d048cdb2",
                    UserName = "mihai@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "MIHAI@TEST.COM",
                    Email = "mihai@test.com",
                    NormalizedUserName = "MIHAI@TEST.COM",
                    FirstName = "Mihai",
                    LastName = "Ionescu",
                    PasswordHash = hasher.HashPassword(null!, "User1!")
                }
            );

            context.UserRoles.AddRange(
                new IdentityUserRole<string>
                {
                    RoleId = "2c5e174e-3b0e-446f-86af-483d56fd7210",
                    UserId = "8e445865-a24d-4543-a6c6-9443d048cdb0"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "2c5e174e-3b0e-446f-86af-483d56fd7211",
                    UserId = "8e445865-a24d-4543-a6c6-9443d048cdb1"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "2c5e174e-3b0e-446f-86af-483d56fd7211",
                    UserId = "8e445865-a24d-4543-a6c6-9443d048cdb2"
                }
            );

            var micDejun = new Category { Name = "Mic dejun" };
            var supe = new Category { Name = "Supe și ciorbe" };
            var desert = new Category { Name = "Desert" };
            context.Categories.AddRange(micDejun, supe, desert);

            var vegetarian = new Tag { Name = "vegetarian" };
            var rapid = new Tag { Name = "rapid" };
            var faraGluten = new Tag { Name = "fără gluten" };
            var ciocolata = new Tag { Name = "ciocolată" };
            context.Tags.AddRange(vegetarian, rapid, faraGluten, ciocolata);

            var now = DateTime.Now;

            context.Recipes.AddRange(
                new Recipe
                {
                    Title = "Clătite cu brânză dulce",
                    Description = "Amestecă făina cu ouăle, laptele și sarea până obții un aluat fluid. Coace clătitele într-o tigaie unsă ușor. Amestecă brânza cu zahărul, umple clătitele și rulează-le.",
                    PrepTimeMinutes = 30,
                    Servings = 4,
                    CreatedAt = now.AddDays(-5),
                    Category = micDejun,
                    UserId = "8e445865-a24d-4543-a6c6-9443d048cdb1",
                    Ingredients = new List<Ingredient>
                    {
                        new Ingredient { Text = "250 g făină" },
                        new Ingredient { Text = "2 ouă" },
                        new Ingredient { Text = "500 ml lapte" },
                        new Ingredient { Text = "1 praf de sare" },
                        new Ingredient { Text = "250 g brânză de vaci" },
                        new Ingredient { Text = "2 linguri zahăr" }
                    },
                    RecipeTags = new List<RecipeTag>
                    {
                        new RecipeTag { Tag = vegetarian },
                        new RecipeTag { Tag = rapid }
                    }
                },
                new Recipe
                {
                    Title = "Ciorbă de legume",
                    Description = "Taie legumele cubulețe și fierbe-le în 2 litri de apă cu sare. Adaugă bulionul și mai fierbe 15 minute. Servește cu pătrunjel verde tocat.",
                    PrepTimeMinutes = 45,
                    Servings = 6,
                    CreatedAt = now.AddDays(-4),
                    Category = supe,
                    UserId = "8e445865-a24d-4543-a6c6-9443d048cdb2",
                    Ingredients = new List<Ingredient>
                    {
                        new Ingredient { Text = "2 morcovi" },
                        new Ingredient { Text = "1 țelină mică" },
                        new Ingredient { Text = "1 ceapă" },
                        new Ingredient { Text = "2 cartofi" },
                        new Ingredient { Text = "1 ardei gras" },
                        new Ingredient { Text = "200 ml bulion" },
                        new Ingredient { Text = "pătrunjel verde" }
                    },
                    RecipeTags = new List<RecipeTag>
                    {
                        new RecipeTag { Tag = vegetarian },
                        new RecipeTag { Tag = faraGluten }
                    }
                },
                new Recipe
                {
                    Title = "Tort de ciocolată",
                    Description = "Topește ciocolata cu untul pe baie de aburi. Bate ouăle cu zahărul, adaugă ciocolata și făina. Coace la 180°C timp de 35 de minute și lasă să se răcească.",
                    PrepTimeMinutes = 90,
                    Servings = 10,
                    CreatedAt = now.AddDays(-3),
                    Category = desert,
                    UserId = "8e445865-a24d-4543-a6c6-9443d048cdb1",
                    Ingredients = new List<Ingredient>
                    {
                        new Ingredient { Text = "200 g ciocolată neagră" },
                        new Ingredient { Text = "150 g unt" },
                        new Ingredient { Text = "4 ouă" },
                        new Ingredient { Text = "150 g zahăr" },
                        new Ingredient { Text = "100 g făină" }
                    },
                    RecipeTags = new List<RecipeTag>
                    {
                        new RecipeTag { Tag = vegetarian },
                        new RecipeTag { Tag = ciocolata }
                    }
                },
                new Recipe
                {
                    Title = "Omletă cu ciuperci",
                    Description = "Călește ciupercile feliate în unt până scad. Toarnă ouăle bătute cu sare și piper și gătește la foc mic până se prind.",
                    PrepTimeMinutes = 15,
                    Servings = 2,
                    CreatedAt = now.AddDays(-2),
                    Category = micDejun,
                    UserId = "8e445865-a24d-4543-a6c6-9443d048cdb2",
                    Ingredients = new List<Ingredient>
                    {
                        new Ingredient { Text = "3 ouă" },
                        new Ingredient { Text = "150 g ciuperci" },
                        new Ingredient { Text = "1 lingură unt" },
                        new Ingredient { Text = "sare și piper" }
                    },
                    RecipeTags = new List<RecipeTag>
                    {
                        new RecipeTag { Tag = rapid },
                        new RecipeTag { Tag = vegetarian },
                        new RecipeTag { Tag = faraGluten }
                    }
                },
                new Recipe
                {
                    Title = "Supă cremă de dovleac",
                    Description = "Călește ceapa în ulei, adaugă dovleacul tăiat cubulețe și supa de legume. Fierbe 25 de minute, mixează și adaugă smântâna.",
                    PrepTimeMinutes = 40,
                    Servings = 4,
                    CreatedAt = now.AddDays(-1),
                    Category = supe,
                    UserId = "8e445865-a24d-4543-a6c6-9443d048cdb0",
                    Ingredients = new List<Ingredient>
                    {
                        new Ingredient { Text = "800 g dovleac" },
                        new Ingredient { Text = "1 ceapă" },
                        new Ingredient { Text = "500 ml supă de legume" },
                        new Ingredient { Text = "100 ml smântână" },
                        new Ingredient { Text = "2 linguri ulei" }
                    },
                    RecipeTags = new List<RecipeTag>
                    {
                        new RecipeTag { Tag = vegetarian },
                        new RecipeTag { Tag = faraGluten }
                    }
                }
            );

            context.SaveChanges();
        }
    }
}
