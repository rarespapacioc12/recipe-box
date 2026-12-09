using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;

namespace RecipeBox.Controllers;

public class RecipesController : Controller
{
    private readonly ApplicationDbContext db;
    public RecipesController(ApplicationDbContext context)
    {
        db = context;
    }

    public async Task<IActionResult> Index()
    {
        var query = db.Recipes
            .Include(r => r.Category)
            .Include(r => r.User)
            .OrderByDescending(r => r.CreatedAt);

        var recipes = await query.ToListAsync();

        ViewBag.Recipes = recipes;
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

        return View(recipe);
    }
}