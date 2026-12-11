using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;

namespace RecipeBox.Controllers;

public class RecipesController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;
    public RecipesController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager
    )
    {
        db = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(int page = 1)
    {
        int perPage = 6;

        var query = db.Recipes
            .Include(r => r.Category)
            .Include(r => r.User)
            .OrderByDescending(r => r.CreatedAt);

        int totalItems = await query.CountAsync();
        int lastPage = (int)Math.Ceiling((double)totalItems / perPage);

        if (page < 1) page = 1;
        if (lastPage > 0 && page > lastPage) page = lastPage;

        var recipes = await query
                .Skip((page - 1) * perPage)
                .Take(perPage)
                .ToListAsync(); ;

        ViewBag.Recipes = recipes;
        ViewBag.CurrentPage = page;
        ViewBag.LastPage = lastPage;

        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"]?.ToString();
        }

        return View();
    }

    public async Task<IActionResult> Show(int id)
    {
        Recipe? recipe = await db.Recipes
                            .Include(r => r.Category)
                            .Include(r => r.User)
                            .Include(r => r.Ingredients)
                            .Include(r => r.RecipeTags)
                                .ThenInclude(rt => rt.Tag)
                            .Where(r => r.Id == id)
                            .FirstOrDefaultAsync();

        if (recipe is null)
        {
            return NotFound();
        }

        ViewBag.CanEdit = recipe.UserId != null &&
            (recipe.UserId == _userManager.GetUserId(User) ||
            User.IsInRole("Admin"));

        return View(recipe);
    }

    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> New()
    {
        Recipe recipe = new Recipe();
        recipe.Categ = await GetAllCategories();
        return View(recipe);
    }

    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> New(Recipe recipe, string? ingredientsText)
    {
        recipe.UserId = _userManager.GetUserId(User);
        recipe.CreatedAt = DateTime.Now;

        if (ModelState.IsValid)
        {
            recipe.Ingredients = ParseIngredients(ingredientsText);
            db.Recipes.Add(recipe);
            await db.SaveChangesAsync();
            TempData["message"] = "Rețeta a fost adăugată";
            return RedirectToAction("Index");
        }
        else
        {
            recipe.Categ = await GetAllCategories();
            ViewBag.IngredientsText = ingredientsText;
            return View(recipe);
        }
    }

    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        Recipe? recipe = await db.Recipes
                           .Include(r => r.Ingredients)
                           .Where(r => r.Id == id)
                           .FirstOrDefaultAsync();
        if (recipe is null)
        {
            return NotFound();
        }

        if (recipe.UserId == _userManager.GetUserId(User) ||
            User.IsInRole("Admin"))
        {
            recipe.Categ = await GetAllCategories();
            ViewBag.IngredientsText = string.Join("\n",
                recipe.Ingredients.Select(i => i.Text));
            return View(recipe);
        }
        else
        {
            TempData["message"] = "Nu aveți dreptul să faceți " +
                "modificări asupra unei rețete care nu vă aparține";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> Edit(int id, Recipe requestRecipe,
        string? ingredientsText)
    {
        Recipe? recipe = await db.Recipes
                                 .Include(r => r.Ingredients)
                                 .Where(r => r.Id == id)
                                 .FirstOrDefaultAsync();

        if (recipe is null)
        {
            return NotFound();
        }

        if (recipe.UserId == _userManager.GetUserId(User) ||
            User.IsInRole("Admin"))
        {
            if(ModelState.IsValid)
            {
                recipe.Title = requestRecipe.Title;
                recipe.Description = requestRecipe.Description;
                recipe.PrepTimeMinutes = requestRecipe.PrepTimeMinutes;
                recipe.Servings = requestRecipe.Servings;
                recipe.CategoryId = requestRecipe.CategoryId;

                db.Ingredients.RemoveRange(recipe.Ingredients);
                recipe.Ingredients = ParseIngredients(ingredientsText);

                await db.SaveChangesAsync();
                TempData["message"] = "Rețeta a fost modificată";
                return RedirectToAction("Index");
            }
            else
            {
                requestRecipe.Id = id;
                requestRecipe.Categ = await GetAllCategories();
                ViewBag.IngredientsText = ingredientsText;
                return View(requestRecipe);
            }
        }
        else
        {
            TempData["message"] = "Nu aveți dreptul să faceți " +
                "modificări asupra unei rețete care nu vă aparține";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        Recipe? recipe = await db.Recipes
                                 .Where(r => r.Id == id)
                                 .FirstOrDefaultAsync();

        if (recipe is null)
        {
            return NotFound();
        }

        if (recipe.UserId == _userManager.GetUserId(User) ||
            User.IsInRole("Admin"))
        {
            db.Recipes.Remove(recipe);
            await db.SaveChangesAsync();
            TempData["message"] = "Rețeta a fost ștearsă";
            return RedirectToAction("Index");
        }
        else
        {
            TempData["message"] = "Nu aveți dreptul să ștergeți " +
                "o rețetă care nu vă aparține";
            return RedirectToAction("Index");
        }
    }

    [NonAction]
    public async Task<IEnumerable<SelectListItem>> GetAllCategories()
    {
        var selectList = new List<SelectListItem>();
        var categories = await (from cat in db.Categories
                                orderby cat.Name
                                select cat).ToListAsync();

        foreach (var category in categories)
        {
            selectList.Add(new SelectListItem
            {
                Value = category.Id.ToString(),
                Text = category.Name
            });
        }

        return selectList;
    }

    [NonAction]
    public List<Ingredient> ParseIngredients(string? text)
    {
        var ingredients = new List<Ingredient>();

        if(string.IsNullOrWhiteSpace(text))
        {
            return ingredients;
        }

        foreach (var line in text.Split('\n'))
        {
            var trimmed = line.Trim();
            if(trimmed != "")
            {
                ingredients.Add(new Ingredient { Text = trimmed });
            }
        }

        return ingredients;
    }
}