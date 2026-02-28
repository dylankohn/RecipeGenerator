using Microsoft.EntityFrameworkCore;
using RecipeGenerator.Models.Entities;

namespace RecipeGenerator.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RecipeEntity> Recipes => Set<RecipeEntity>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<RecipeIngredient> RecipeIngredients => Set<RecipeIngredient>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(user => user.Id);

            entity.Property(user => user.Username)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(user => user.Email)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(user => user.PasswordHash)
                .HasMaxLength(255)
                .IsRequired();

            entity.HasIndex(user => user.Username)
                .IsUnique();

            entity.HasIndex(user => user.Email)
                .IsUnique();
        });

        modelBuilder.Entity<RecipeEntity>(entity =>
        {
            entity.ToTable("Recipes");
            entity.HasKey(recipe => recipe.Id);

            entity.Property(recipe => recipe.Title)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(recipe => recipe.Instructions)
                .HasMaxLength(4000)
                .IsRequired();

            entity.Property(recipe => recipe.Servings)
                .HasDefaultValue(1)
                .IsRequired();

            entity.HasOne(recipe => recipe.User)
                .WithMany(user => user.Recipes)
                .HasForeignKey(recipe => recipe.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(recipe => recipe.UserId);
        });

        modelBuilder.Entity<Ingredient>(entity =>
        {
            entity.ToTable("Ingredients");
            entity.HasKey(ingredient => ingredient.Id);

            entity.Property(ingredient => ingredient.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(ingredient => ingredient.Name)
                .IsUnique();
        });

        modelBuilder.Entity<RecipeIngredient>(entity =>
        {
            entity.ToTable("RecipeIngredients");
            entity.HasKey(recipeIngredient => new { recipeIngredient.RecipeId, recipeIngredient.IngredientId });

            entity.Property(recipeIngredient => recipeIngredient.Quantity)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            entity.Property(recipeIngredient => recipeIngredient.Unit)
                .HasMaxLength(20);

            entity.HasOne(recipeIngredient => recipeIngredient.Recipe)
                .WithMany(recipe => recipe.RecipeIngredients)
                .HasForeignKey(recipeIngredient => recipeIngredient.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(recipeIngredient => recipeIngredient.Ingredient)
                .WithMany(ingredient => ingredient.RecipeIngredients)
                .HasForeignKey(recipeIngredient => recipeIngredient.IngredientId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}