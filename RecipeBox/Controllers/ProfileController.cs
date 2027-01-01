using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;
using RecipeBox.ViewModels;

namespace RecipeBox.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public ProfileController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment env)
        {
            db = context;
            _userManager = userManager;
            _env = env;
        }

        [Authorize]
        public async Task<IActionResult> Index(string tab = "recipes")
        {
            var user = await _userManager.GetUserAsync(User);
            if(user == null)
            {
                return Challenge();
            }

            if(tab != "recipes" &&  tab != "collections" && tab != "edit")
            {
                tab = "recipes";
            }

            var recipes = await db.Recipes 
                .Where(r => r.UserId == user.Id)
                .Include(r => r.Category)
                .Include(r => r.User)
                .Include(r => r.RecipeTags)
                    .ThenInclude(rt => rt.Tag)
                .Include(r => r.MediaItems)
                .Include(r => r.Votes)
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(c => c.Id)
                .ToListAsync();

            var collections = await db.Collections
                .Where(c => c.UserId == user.Id)
                .Include(c => c.CollectionRecipes)
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.Id)
                .ToListAsync();

            var model = new ProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                DisplayName = user.DisplayName,
                Bio = user.Bio,
                AvatarPath = user.AvatarPath,
                ActiveTab = tab,
                Recipes = await GetUserRecipesAsync(user.Id),
                Collections = await GetUserCollectionsAsync(user.Id)

            };

            ViewBag.CurrentUserId = user.Id;
            return View(model);
        }

        public async Task<IActionResult> Show(string id, string tab = "recipes")
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }
            var currentUserId = _userManager.GetUserId(User);
            if(currentUserId == id)
            {
                return RedirectToAction(nameof(Index), new { tab });
            }

            var user = await _userManager.FindByIdAsync(id);
            if(user == null)
            {
                return NotFound();
            }

            if(tab != "recipes" && tab != "collections")
            {
                tab = "recipes";
            }

            var model = new ProfileViewModel
            {
                DisplayName = user.DisplayName,
                Bio = user.Bio,
                AvatarPath = user.AvatarPath,
                ActiveTab = tab,
                Recipes = await GetUserRecipesAsync(user.Id),
                Collections = await GetUserCollectionsAsync(user.Id, onlyPublic: true)
            };

            ViewBag.CurrentUserId = currentUserId;
            ViewBag.ProfileUserId = user.Id;
            return View(model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var trimDisplayName = string.IsNullOrWhiteSpace(model.DisplayName) ? null : model.DisplayName.Trim();

            if(ModelState.IsValid && trimDisplayName != null)
            {
                var isTaken = await db.Users.AnyAsync(u =>
                    u.Id != user.Id &&
                    u.DisplayName != null &&
                    u.DisplayName.ToLower() == trimDisplayName.ToLower());

                if(isTaken)
                {
                    ModelState.AddModelError(nameof(model.DisplayName), "Acest username este deja folosit de un alt utilizator.");
                }
            }


            var hasNewAvatar = model.AvatarFile != null && model.AvatarFile.Length > 0;
            if(hasNewAvatar)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(model.AvatarFile!.FileName).ToLowerInvariant();
                const long maxFileSize = 10 * 1024 * 1024;

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(nameof(model.AvatarFile), "Poza trebuie să fie în format .jpg, .jpeg, .png sau .webp.");
                }
                else if(model.AvatarFile.Length > maxFileSize)
                {
                    ModelState.AddModelError(nameof(model.AvatarFile), "Poza nu poate depăși 10 MB");
                }
            }

            if(!ModelState.IsValid)
            {
                model.AvatarPath = user.AvatarPath;
                model.Recipes = await GetUserRecipesAsync(user.Id);
                model.Collections = await GetUserCollectionsAsync(user.Id);

                model.ActiveTab = "edit";

                ViewBag.CurrentUserId = user.Id;
                return View("Index", model);
            }

            string? oldAvatarPath = user.AvatarPath;
            string? newFilePath = null;

            if(hasNewAvatar)
            { 
                var extension = Path.GetExtension(model.AvatarFile!.FileName).ToLowerInvariant();
                var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "avatars");
                Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}{extension}";
                newFilePath = Path.Combine(uploadsFolder, fileName);

                using(var stream = new FileStream(newFilePath, FileMode.Create))
                {
                    await model.AvatarFile.CopyToAsync(stream);
                }
                user.AvatarPath = $"/images/avatars/{fileName}";
            }

            user.FirstName = string.IsNullOrWhiteSpace(model.FirstName) ? null : model.FirstName.Trim();
            user.LastName = string.IsNullOrWhiteSpace(model.LastName) ? null : model.LastName.Trim();
            user.DisplayName = trimDisplayName;
            user.Bio = string.IsNullOrWhiteSpace(model.Bio) ? null : model.Bio.Trim();

            var result = await _userManager.UpdateAsync(user);
            if(!result.Succeeded)
            {
                if(newFilePath != null && System.IO.File.Exists(newFilePath))
                {
                    System.IO.File.Delete(newFilePath);
                }
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                model.AvatarPath = oldAvatarPath;
                model.Recipes = await GetUserRecipesAsync(user.Id);
                model.Collections = await GetUserCollectionsAsync(user.Id);
                model.ActiveTab = "edit";

                ViewBag.CurrentUserId = user.Id;

                return View("Index", model);
            }

            if(hasNewAvatar && !string.IsNullOrEmpty(oldAvatarPath) &&
                oldAvatarPath.StartsWith("/images/avatars/"))
            {
                var oldFilePath = Path.Combine(
                    _env.WebRootPath,
                    "images",
                    "avatars",
                    Path.GetFileName(oldAvatarPath));

                if (System.IO.File.Exists(oldFilePath))
                {
                    System.IO.File.Delete(oldFilePath);
                }
            }

            TempData["message"] = "Profilul a fost actualizat.";
            return RedirectToAction(nameof(Index), new { tab = "edit" });
        }

        private Task<List<Recipe>> GetUserRecipesAsync(string userId)
        {
            return db.Recipes
                .Where(r => r.UserId == userId)
                .Include(r => r.Category)
                .Include(r => r.User)
                .Include(r => r.RecipeTags)
                    .ThenInclude(rt => rt.Tag)
                .Include(r => r.MediaItems)
                .Include(r => r.Votes)
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(c => c.Id)
                .ToListAsync();

        }

        private Task<List<Collection>> GetUserCollectionsAsync(string userId, bool onlyPublic = false)
        {
            var query = db.Collections.Where(c => c.UserId == userId);
            if (onlyPublic)
            {
                query = query.Where(c => c.IsPublic);
            }
            return query
                .Include(c => c.CollectionRecipes)
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.Id)
                .ToListAsync();
        }
    }

    

}
