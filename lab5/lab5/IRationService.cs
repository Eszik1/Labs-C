using System.Collections.Generic;

namespace lab5
{
    public interface IRationService
    {
        IReadOnlyList<Ingredient> Ingredients { get; }
        IReadOnlyList<Salad> Salads { get; }

        void AddIngredient(Ingredient ingredient);
        void EditIngredient(int index, string? name, double? weight, double? caloriesPer100g, string? color, IngredientCategory? category);
        void RemoveIngredient(int index);
        void SaveIngredients();
        void LoadIngredients();

        void CreateSalad(string name);
        void CreateSampleSaladWithBuilder();
        void RemoveSalad(int saladIndex);
        void AddIngredientToSalad(int saladIndex, int ingredientIndex);
        void RemoveIngredientFromSalad(int saladIndex, int ingredientIndex);
        void SortSaladVegetables(int saladIndex, SortParameter parameter);
        List<Vegetable> FindVegetablesByCalories(int saladIndex, double minCalories, double maxCalories);
        void SaveSalads();
        void LoadSalads();
    }
}