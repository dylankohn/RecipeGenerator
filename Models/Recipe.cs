namespace RecipeGenerator.Models;

public class Recipe
{
    public string Title { get; set; } = "";
    public List<string> Ingredients { get; set; } = new();
    public string Instructions { get; set; } = "";
}