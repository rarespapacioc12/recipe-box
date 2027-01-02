using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;
using RecipeBox.Services;

namespace RecipeBox.Controllers;

public class RecipesController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;
    private readonly IRecipeSearchService _searchService;
    private readonly IRecipeAiService _aiService;
    public RecipesController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment env,
        IRecipeSearchService searchService,
        IRecipeAiService aiService
    )
    {
        db = context;
        _userManager = userManager;
        _env = env;
        _searchService = searchService;
        _aiService = aiService;
    }

    public async Task<IActionResult> Index(int page = 1, string sort = "recent", string? search = null)
    {
        int perPage = 6;

        sort = sort == "popular" ? "popular" : "recent";
        string? trimSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();

        IQueryable<Recipe> recipes = db.Recipes
            .Include(r => r.Category)
            .Include(r => r.User)
            .Include(r => r.Votes);

        recipes = _searchService.Search(recipes, trimSearch);

        IOrderedQueryable<Recipe> query = sort == "popular"
            ? recipes.OrderByDescending(r => r.Votes.Count)
                     .ThenByDescending(r => r.CreatedAt)
                     .ThenBy(r => r.Id)
            : recipes.OrderByDescending(r => r.CreatedAt)
                     .ThenBy(r => r.Id);

        int totalItems = await query.CountAsync();
        int lastPage = (int)Math.Ceiling((double)totalItems / perPage);

        if (page < 1) page = 1;
        if (lastPage > 0 && page > lastPage) page = lastPage;

        var pageRecipes = await query
            .Skip((page - 1) * perPage)
            .Take(perPage)
            .ToListAsync();

        ViewBag.Recipes = pageRecipes;
        ViewBag.CurrentPage = page;
        ViewBag.LastPage = lastPage;
        ViewBag.Sort = sort;
        ViewBag.SearchString = trimSearch;
        ViewBag.CurrentUserId = _userManager.GetUserId(User);

        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"]?.ToString();
        }

        return View();
    }

    public async Task<IActionResult> Show(int id, int page = 1)
    {
        Recipe? recipe = await db.Recipes
                            .Include(r => r.Category)
                            .Include(r => r.User)
                            .Include(r => r.Ingredients)
                            .Include(r => r.RecipeTags)
                                .ThenInclude(rt => rt.Tag)
                            .Include(r => r.Comments)
                                .ThenInclude(c => c.User)
                            .Include(r => r.Votes)
                            .Where(r => r.Id == id)
                            .FirstOrDefaultAsync();

        if (recipe is null)
        {
            return NotFound();
        }

        ViewBag.CurrentUserId = _userManager.GetUserId(User);
        ViewBag.CanEdit = recipe.UserId != null &&
            (recipe.UserId == _userManager.GetUserId(User) ||
            User.IsInRole("Admin"));

        await LoadComments(id, page);
        await LoadUserCollection();
        return View(recipe);
    }

    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Show(int id, [FromForm] Comment com)
    {
        com.Id = 0;
        com.RecipeId = id;

        if (!await db.Recipes.AnyAsync(r => r.Id == id))
        {
            return NotFound();
        }

        com.Date = DateTime.Now;
        com.UserId = _userManager.GetUserId(User);

        ModelState.Remove(nameof(Comment.UserId));
        ModelState.Remove(nameof(Comment.Recipe));
        ModelState.Remove(nameof(Comment.User));

        if (ModelState.IsValid)
        {
            db.Comments.Add(com);
            await db.SaveChangesAsync();
            return Redirect("/Recipes/Show/" + com.RecipeId);
        }
        else
        {
            Recipe? rec = await db.Recipes
                                .Include(r => r.Category)
                                .Include(r => r.User)
                                .Include(r => r.Ingredients)
                                .Include(r => r.RecipeTags)
                                    .ThenInclude(rt => rt.Tag)
                                .Include(r => r.Comments)
                                    .ThenInclude(c => c.User)
                                .Include(r => r.Votes)
                                .Where(r => r.Id == com.RecipeId)
                                .FirstOrDefaultAsync();
            if (rec is null)
            {
                return NotFound();
            }

            ViewBag.CurrentUserId = _userManager.GetUserId(User);
            ViewBag.CanEdit = rec.UserId != null &&
                (rec.UserId == _userManager.GetUserId(User) ||
                User.IsInRole("Admin"));

            await LoadComments(id, 1);
            await LoadUserCollection();
            return View(rec);
        }
    }

    [NonAction]
    public async Task LoadComments(int recipeId, int page)
    {
        int perPage = 5;

        var query = db.Comments
            .Include(c => c.User)
            .Where(c => c.RecipeId == recipeId)
            .OrderByDescending(c => c.Date)
            .ThenByDescending(c => c.Id);

        int total = await query.CountAsync();
        int lastPage = (int)Math.Ceiling((double)total / perPage);

        if (page > lastPage) page = lastPage;
        if (page < 1) page = 1;

        ViewBag.Comments = await query.Skip((page - 1) * perPage).Take(perPage).ToListAsync();
        ViewBag.CommentCount = total;
        ViewBag.CurrentPage = page;
        ViewBag.LastPage = lastPage;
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
    public async Task<IActionResult> New(Recipe recipe, string? ingredientsText, IFormFile? mediaFile, string? embedUrl)
    {
        recipe.UserId = _userManager.GetUserId(User);
        recipe.CreatedAt = DateTime.Now;

        ValidateMedia(mediaFile, embedUrl);

        if (ModelState.IsValid)
        {
            recipe.Ingredients = ParseIngredients(ingredientsText);
            recipe.MediaItems = await BuildMedia(mediaFile, embedUrl);
            db.Recipes.Add(recipe);
            await db.SaveChangesAsync();
            TempData["message"] = "Rețeta a fost adăugată";
            return RedirectToAction("Index");
        }
        else
        {
            recipe.Categ = await GetAllCategories();
            ViewBag.IngredientsText = ingredientsText;
            ViewBag.EmbedUrl = embedUrl;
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
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> Edit(int id, Recipe requestRecipe,
        string? ingredientsText, IFormFile? mediaFile, string? embedUrl)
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
            ValidateMedia(mediaFile, embedUrl);

            if(ModelState.IsValid)
            {
                recipe.Title = requestRecipe.Title;
                recipe.Description = requestRecipe.Description;
                recipe.PrepTimeMinutes = requestRecipe.PrepTimeMinutes;
                recipe.Servings = requestRecipe.Servings;
                recipe.CategoryId = requestRecipe.CategoryId;

                db.Ingredients.RemoveRange(recipe.Ingredients);
                recipe.Ingredients = ParseIngredients(ingredientsText);

                foreach (var media in await BuildMedia(mediaFile, embedUrl))
                {
                    recipe.MediaItems.Add(media);
                }

                await db.SaveChangesAsync();
                TempData["message"] = "Rețeta a fost modificată";
                return RedirectToAction("Index");
            }
            else
            {
                requestRecipe.Id = id;
                requestRecipe.Categ = await GetAllCategories();
                ViewBag.IngredientsText = ingredientsText;
                ViewBag.EmbedUrl = embedUrl;
                return View(requestRecipe);
            }
        }
        else
        {
            TempData["message"] = "Nu aveți dreptul să faceți " +
                "modificări asupra unei rețete care nu vă aparține";
            TempData["messageType"] = "alert-danger";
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
            TempData["messageType"] = "alert-danger";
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

    [NonAction]
    public void ValidateMedia(IFormFile? mediaFile, string? embedUrl)
    {
        if(mediaFile != null && mediaFile.Length > 0)
        {
            var allowedExtensions = new[]
            {
                ".jpg", ".jpeg", ".png", ".gif", ".mp4", ".mov"
            };
            var fileExtension =
                Path.GetExtension(mediaFile.FileName).ToLowerInvariant();

            if(!allowedExtensions.Contains(fileExtension))
            {
                ModelState.AddModelError("mediaFile",
                    "Fișierul trebuie să fie o imagine (jpg, jpeg, " +
                    "png, gif) sau un video (mp4, mov).");
            }
            else if(mediaFile.Length > 10 * 1024 * 1024)
            {
                ModelState.AddModelError("mediaFile", "Fișierul " +
                    "nu poate depăși 10 MB.");
            }
        }

        if(!string.IsNullOrWhiteSpace(embedUrl))
        {
            if(!Uri.TryCreate(embedUrl.Trim(), UriKind.Absolute,
                out Uri? uri) || (uri.Scheme != Uri.UriSchemeHttp &&
                uri.Scheme != Uri.UriSchemeHttps))
            {
                ModelState.AddModelError("embedUrl", "Linkul embed " +
                    "trebuie să înceapă cu http:// sau https://");
            }
        }
    }

    [NonAction]
    public async Task<List<Media>> BuildMedia(IFormFile? mediaFile,
        string? embedUrl)
    {
        var mediaItems = new List<Media>();

        if(mediaFile != null && mediaFile.Length > 0)
        {
            var fileExtension = Path.GetExtension(mediaFile.FileName).ToLowerInvariant();
            var fileName = Guid.NewGuid().ToString() + fileExtension;
            var imagesFolder = Path.Combine(_env.WebRootPath, "images");

            Directory.CreateDirectory(imagesFolder);
            var storagePath = Path.Combine(imagesFolder, fileName);

            using (var fileStream = new FileStream(storagePath, FileMode.Create))
            {
                await mediaFile.CopyToAsync(fileStream);
            }

            mediaItems.Add(new Media
            {
                Type = (fileExtension == ".mp4" || fileExtension == ".mov") ?
                MediaType.Video : MediaType.Image,
                PathOrUrl = "/images/" + fileName
            });
        }
        if (!string.IsNullOrWhiteSpace(embedUrl))
        {
            mediaItems.Add(new Media
            {
                Type = MediaType.Embed,
                PathOrUrl = embedUrl.Trim()
            });
        }

        return mediaItems;
    }

    [HttpPost]
    [Authorize (Roles = "User,Admin")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> ToggleVote(int recipeId)
    {
        var userId = _userManager.GetUserId(User);

        Recipe? recipe = await db.Recipes
                                 .Where(r => r.Id == recipeId)
                                 .FirstOrDefaultAsync();
        if(recipe is null)
        {
            return NotFound();
        }

        Vote? existingVote = await db.Votes
                                     .Where(v => v.RecipeId == recipeId && v.UserId == userId)
                                     .FirstOrDefaultAsync();

        bool liked;
        if(existingVote is not null)
        {
            liked = false;
            db.Votes.Remove(existingVote);
        }
        else
        {
            Vote vote = new Vote { RecipeId = recipeId, UserId = userId!, CreatedAt = DateTime.Now };
            liked = true;
            db.Votes.Add(vote);
        }

        await db.SaveChangesAsync();

        int votesCount = await db.Votes
                         .Where(v => v.RecipeId == recipeId)
                         .CountAsync();

        return Json(new { liked = liked, votesCount = votesCount });

    }

    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Analyze(int id, CancellationToken cancellationToken)
    {
        Recipe? recipe = await db.Recipes
            .AsNoTracking()
            .Include(r => r.Ingredients)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (recipe is null)
        {
            return NotFound(new RecipeAnalysisResult
            {
                Success = false,
                ErrorMessage = "Rețeta nu a fost găsită"
            });
        }

        var ingredientsText = string.Join("\n", recipe.Ingredients
            .Select(i => i.Text?.Trim())
            .Where(t => !string.IsNullOrEmpty(t)));

        var result = await _aiService.AnalyzeRecipeAsync(
            recipe.Title,
            ingredientsText,
            recipe.Description,
            recipe.Servings,
            cancellationToken);
        return Json(result);
        
    }

    [NonAction]
    public async Task LoadUserCollection()
    {
        string? currentUserId = _userManager.GetUserId(User);
        if(currentUserId != null && (User.IsInRole("User") || User.IsInRole("Admin")))
        {
            ViewBag.UserCollections = await db.Collections
                .Where(c => c.UserId == currentUserId)
                .Include(c => c.CollectionRecipes)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
        else
        {
            ViewBag.UserCollections = new List<Collection>();
        }
    }

}