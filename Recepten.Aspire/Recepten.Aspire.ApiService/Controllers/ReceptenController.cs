using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recepten.Common;
using Recepten.Common.Entities;
using System.Collections.Immutable;


namespace Recepten.Aspire.ApiService.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class ReceptenController : ControllerBase
{
    private readonly ReceptDbContext _db;
    public ReceptenController(ReceptDbContext db)
    {
        _db = db;
    }
    [HttpGet]
    public async Task<IEnumerable<object>> ObjectsAsync()        
    {                
        var result = await _db.Recipes.ToListAsync();
        return result.Cast<object>().ToList();
    }
    [HttpGet]
    public async Task<IEnumerable<Recipe>> RecipesAsync()
    {
        var result = await _db.Recipes.ToListAsync();
          return result.ToList();
    }
    [HttpGet]
    public async Task<IEnumerable<Ingredient>> IngredientsAsync()
    {
        var result = await _db.Ingredients.ToListAsync();
        return result.ToImmutableList();
    }
    [HttpGet]
    public async Task<IEnumerable<FoodCategory>> CategoriesAsync()
    {
        var result = await _db.FoodCategories.ToListAsync();
        return result.ToImmutableList();
    }
}
