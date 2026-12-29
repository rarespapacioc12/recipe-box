using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;

namespace RecipeBox.Controllers;

public class CollectionsController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;

    public CollectionsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        db = context;
        _userManager = userManager;
    }

    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> Index()
    {
        string? currentUserId = _userManager.GetUserId(User);

        var collections = await db.Collections
            .Where(c => c.UserId == currentUserId)
            .Include(c => c.CollectionRecipes)
            .OrderByDescending(c => c.CreatedAt)
            .ThenByDescending(c => c.Id)
            .ToListAsync();

        ViewBag.CurrentUserId = currentUserId;

        if(TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"]?.ToString();
            ViewBag.MessageType = TempData["messageType"]?.ToString();
        }
        return View(collections);

    }

    public async Task<IActionResult> Show(int id)
    {
        Collection? collection = await db.Collections
            .Include(c => c.User)
            .Include(c => c.CollectionRecipes)
                .ThenInclude(cr => cr.Recipe!)
                    .ThenInclude(r => r.Category)
            .Include(c => c.CollectionRecipes)
                .ThenInclude(cr => cr.Recipe!)
                    .ThenInclude(r => r.MediaItems)
            .Include(c => c.CollectionRecipes)
                .ThenInclude(cr => cr.Recipe!)
                    .ThenInclude(r => r.User)
            .Include(c => c.CollectionRecipes)
                .ThenInclude(cr => cr.Recipe!)
                    .ThenInclude(r => r.Votes)
            .FirstOrDefaultAsync(c => c.Id == id);

        if(collection is null)
        {
            return NotFound();
        }

        string? currentUserId = _userManager.GetUserId(User);
        bool isCreator = currentUserId != null && collection.UserId == currentUserId;
        bool isAdmin = User.IsInRole("Admin");

        if(!collection.IsPublic && !isCreator && !isAdmin)
        {
            TempData["message"] = "Nu aveți dreptul de a vizualiza această colecție de rețete";
            TempData["messageType"] = "alert-danger";
            if(User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index");
            }
            else
            {
                return RedirectToAction("Index", "Recipes");
            }
        }

        ViewBag.CurrentUserId = currentUserId;
        ViewBag.CanEdit = isCreator || isAdmin;

        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"]?.ToString();
            ViewBag.MessageType = TempData["messageType"]?.ToString();
        }

        return View(collection);

    }

    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public IActionResult New()
    {
        return View(new Collection());
    }


    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> New(Collection collection)
    {
        collection.Id = 0;
        collection.UserId = _userManager.GetUserId(User);
        collection.CreatedAt = DateTime.Now;

        ModelState.Remove(nameof(Collection.UserId));
        ModelState.Remove(nameof(Collection.User));
        ModelState.Remove(nameof(Collection.CollectionRecipes));

        if(ModelState.IsValid)
        {
            collection.Name = collection.Name.Trim();
            if(string.IsNullOrWhiteSpace(collection.Description))
            {
                collection.Description = null;
            }
            else
            {
                collection.Description = collection.Description.Trim();
            }
            db.Collections.Add(collection);
            await db.SaveChangesAsync();
            TempData["message"] = "Colecția a fost creată";
            return RedirectToAction("Show", new { id = collection.Id });
        }
        return View(collection);
    }


    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        Collection? collection = await db.Collections.FindAsync(id);
        if(collection is null)
        {
            return NotFound();
        }
        if(collection.UserId == _userManager.GetUserId(User) || User.IsInRole("Admin"))
        {
            return View(collection);
        }
        TempData["message"] = "Nu aveți dreptul să editați această colecție";
        TempData["messageType"] = "alert-danger";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Collection requestCollection)
    {
        Collection? collection = await db.Collections.FindAsync(id);
        if (collection is null)
        {
            return NotFound();
        }

        if (collection.UserId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
        {
            TempData["message"] = "Nu aveți dreptul să editați această colecție";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");
        }

        ModelState.Remove(nameof(Collection.UserId));
        ModelState.Remove(nameof(Collection.User));
        ModelState.Remove(nameof(Collection.CollectionRecipes));

        if(ModelState.IsValid)
        {
            collection.Name = requestCollection.Name.Trim();
            if (string.IsNullOrWhiteSpace(collection.Description))
            {
                collection.Description = null;
            }
            else
            {
                collection.Description = requestCollection.Description.Trim();
            }
            collection.IsPublic = requestCollection.IsPublic;
            await db.SaveChangesAsync();
            TempData["message"] = "Colecția a fost editată";
            return RedirectToAction("Show", new { id = collection.Id });
        }
        requestCollection.Id = id;
        return View(requestCollection);
    }

    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        Collection? collection = await db.Collections.FindAsync(id);
        if (collection is null)
        {
            return NotFound();
        }
        if(collection.UserId == _userManager.GetUserId(User) || User.IsInRole("Admin"))
        {
            db.Collections.Remove(collection);
            await db.SaveChangesAsync();
            TempData["message"] = "Colecția a fost ștearsă";
            return RedirectToAction("Index");
        }

        TempData["message"] = "Nu aveți dreptul să ștergeți această colecție";
        TempData["messageType"] = "alert-danger";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePublic(int id)
    {
        Collection? collection = await db.Collections.FindAsync(id);
        if (collection is null)
        {
            return NotFound();
        }

        if (collection.UserId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
        {
            return NotFound();
        }

        collection.IsPublic = !collection.IsPublic;
        await db.SaveChangesAsync();

        return Json(new { isPublic = collection.IsPublic }); 
    }

    public async Task<IActionResult> Public()
    {
        var collections = await db.Collections
            .Where(c => c.IsPublic)
            .Include(c => c.User)
            .Include(c => c.CollectionRecipes)
            .OrderByDescending(c => c.CreatedAt)
            .ThenByDescending(c => c.Id)
            .ToListAsync();

        ViewBag.CurrentUserId = _userManager.GetUserId(User);
        return View(collections);
    }

    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddRecipe(int collectionId, int recipeId)
    {
        Collection? collection = await db.Collections.FindAsync(collectionId);
        if (collection is null)
        {
            return NotFound();
        }

        if (collection.UserId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
        {
            TempData["message"] = "Nu aveți dreptul să modificați această colecție";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");
        }

        bool isRecipe = await db.Recipes.AnyAsync(r => r.Id == recipeId);
        if(!isRecipe)
        {
            return NotFound();
        }

        bool recipeExists = await db.CollectionRecipes.AnyAsync(cr => cr.CollectionId == collectionId
            && cr.RecipeId == recipeId);

        if(recipeExists)
        {
            TempData["message"] = "Rețeta se află deja în această colecție";
            TempData["messageType"] = "alert-danger";
        }
        else
        {
            db.CollectionRecipes.Add(new CollectionRecipe
            {
                CollectionId = collectionId,
                RecipeId = recipeId,
                AddedAt = DateTime.Now
            });
            await db.SaveChangesAsync();
            TempData["message"] = "Rețeta a fost adăugată în colecție";
        }
        return RedirectToAction("Show", "Recipes", new { id = recipeId });
    }

    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveRecipe(int collectionId, int recipeId)
    {
        Collection? collection = await db.Collections.FindAsync(collectionId);
        if (collection is null)
        {
            return NotFound();
        }

        if (collection.UserId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
        {
            TempData["message"] = "Nu aveți dreptul să modificați această colecție";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");
        }
        CollectionRecipe? collectionRecipe = await db.CollectionRecipes.FindAsync(collectionId, recipeId);
        if(collectionRecipe is null)
        {
            return NotFound();
        }
        db.CollectionRecipes.Remove(collectionRecipe);
        await db.SaveChangesAsync();
        TempData["message"] = "Rețeta a fost scoasă din colecție";
        return RedirectToAction("Show", new { id = collectionId });

    }


}
