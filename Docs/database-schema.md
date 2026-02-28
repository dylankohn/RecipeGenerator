# Database Schema Design

This project now includes an EF Core schema for users, recipes, and ingredients.

## Tables

### Users
- `Id` (PK, int)
- `Username` (nvarchar(100), unique, required)
- `Email` (nvarchar(255), unique, required)
- `PasswordHash` (nvarchar(255), required)
- `CreatedAtUtc` (datetime)
- `UpdatedAtUtc` (datetime)

### Recipes
- `Id` (PK, int)
- `UserId` (FK -> Users.Id, required)
- `Title` (nvarchar(200), required)
- `Instructions` (nvarchar(4000), required)
- `Servings` (int, default 1)
- `CreatedAtUtc` (datetime)
- `UpdatedAtUtc` (datetime)

### Ingredients
- `Id` (PK, int)
- `Name` (nvarchar(100), unique, required)

### RecipeIngredients
- `RecipeId` (FK -> Recipes.Id, part of composite PK)
- `IngredientId` (FK -> Ingredients.Id, part of composite PK)
- `Quantity` (decimal(10,2), required)
- `Unit` (nvarchar(20), nullable)

## Relationships
- One `User` has many `Recipes`.
- One `Recipe` has many `RecipeIngredients`.
- One `Ingredient` has many `RecipeIngredients`.
- `Recipes` and `Ingredients` are many-to-many through `RecipeIngredients`.

## Constraint and index notes
- Unique indexes:
  - `Users.Username`
  - `Users.Email`
  - `Ingredients.Name`
- Additional index:
  - `Recipes.UserId`
- Composite primary key:
  - `RecipeIngredients(RecipeId, IngredientId)`
- Delete behavior:
  - Deleting a recipe cascades to its recipe ingredients.
  - Deleting an ingredient or user is restricted if dependent rows exist.
