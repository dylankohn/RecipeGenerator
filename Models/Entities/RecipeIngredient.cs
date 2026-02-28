namespace RecipeGenerator.Models.Entities;

public class RecipeIngredient
{
    public int RecipeId { get; set; }
    public int IngredientId { get; set; }
    public decimal Quantity { get; set; }
    public string? Unit { get; set; }

    public RecipeEntity Recipe { get; set; } = null!;
    public Ingredient Ingredient { get; set; } = null!;
}