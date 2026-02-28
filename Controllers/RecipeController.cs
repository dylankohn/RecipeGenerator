using Microsoft.AspNetCore.Mvc;
using RecipeGenerator.Services;
using RecipeGenerator.Models;

namespace RecipeGenerator.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipeController : ControllerBase
{
    private readonly RecipeService _recipeService;

    public RecipeController(RecipeService recipeService)
    {
        _recipeService = recipeService;
    }

    [HttpPost("generate")]
    public ActionResult<Recipe> GenerateRecipe([FromBody] List<string> ingredients)
    {
        var recipe = _recipeService.GenerateRecipe(ingredients);
        return Ok(recipe);
    }
}