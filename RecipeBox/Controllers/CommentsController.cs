using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RecipeBox.Data;
using RecipeBox.Models;

namespace RecipeBox.Controllers;
public class CommentsController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;

    public CommentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        db = context;
        _userManager = userManager;

    }

    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        Comment? com = await db.Comments.FindAsync(id);
        if(com is null)
        {
            return NotFound();
        }

        if(com.UserId == _userManager.GetUserId(User) || User.IsInRole("Admin"))
        {
            return View(com);
        }
        else
        {
            TempData["message"] = "Nu aveți dreptul să editați comentariul";
            TempData["messageType"] = "alert-danger";
            return Redirect("/Recipes/Show/" + com.RecipeId);
        }
    }

    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Comment requestComment)
    {
        Comment? com = await db.Comments.FindAsync(id);
        if(com is null)
        {
            return NotFound();
        }

        if(com.UserId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
        {
            TempData["message"] = "Nu aveți dreptul să editați comentariul";
            TempData["messageType"] = "alert-danger";
            return Redirect("/Recipes/Show/" + com.RecipeId);
        }

        if(ModelState.IsValid)
        {
            com.Content = requestComment.Content;
            await db.SaveChangesAsync();
            return Redirect("/Recipes/Show/" + com.RecipeId);
        }
        else
        {
            requestComment.Id = id;
            requestComment.RecipeId = com.RecipeId;
            return View(requestComment);
        }

    }

    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        Comment? com = await db.Comments.FindAsync(id);
        if(com is null)
        {
            return NotFound();
        }
        if (com.UserId == _userManager.GetUserId(User) || User.IsInRole("Admin"))
        {
            db.Comments.Remove(com);
            await db.SaveChangesAsync();
            return Redirect("/Recipes/Show/" + com.RecipeId);
        }
        else
        {
            TempData["message"] = "Nu aveți dreptul să ștergeți comentariul";
            TempData["messageType"] = "alert-danger";
            return Redirect("/Recipes/Show/" + com.RecipeId);
        }
    }

    
}
