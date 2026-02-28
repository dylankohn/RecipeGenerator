using RecipeGenerator.Models;

namespace RecipeGenerator.Services;

public class RecipeService
{
    public Recipe GenerateRecipe(List<string> ingredients)
    {
        return new Recipe
        {
            Title = "Custom Recipe",
            Ingredients = ingredients,
            Instructions = "Mix all ingredients together and cook for 20 minutes."
        };
    }
}