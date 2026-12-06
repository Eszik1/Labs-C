using System;
using System.Collections.Generic;

namespace lab5
{
    public sealed class RationService : IRationService
    {
        private readonly IIngredientDao _ingredientDao;
        private readonly ISaladDao _saladDao;
        private List<Ingredient> _ingredients = new();
        private List<Salad> _salads = new();

        public RationService(IIngredientDao? ingredientDao = null, ISaladDao? saladDao = null)
        {
            _ingredientDao = ingredientDao ?? new IngredientDao();
            _saladDao = saladDao ?? new SaladDao();
        }

        public IReadOnlyList<Ingredient> Ingredients => _ingredients;
        public IReadOnlyList<Salad> Salads => _salads;

        public void AddIngredient(Ingredient ingredient)
        {
            ValidateOrThrow(ingredient);
            _ingredients.Add(ingredient);
        }

        public void EditIngredient(
            int index,
            string? name,
            double? weight,
            double? caloriesPer100g,
            string? color,
            IngredientCategory? category)
        {
            if (index < 0 || index >= _ingredients.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Выберите ингредиент.");

            Ingredient item = _ingredients[index];
            if (!string.IsNullOrWhiteSpace(name))
                item.Name = name.Trim();
            if (weight.HasValue)
                item.Weight = weight.Value;
            if (caloriesPer100g.HasValue)
                item.CaloriesPer100g = caloriesPer100g.Value;

            if (item is Vegetable veg && !string.IsNullOrWhiteSpace(color))
                veg.Color = color.Trim();
            else if (item is OtherIngredient other && category.HasValue)
                other.Category = category.Value;

            ValidateOrThrow(item);
        }

        public void RemoveIngredient(int index)
        {
            if (index < 0 || index >= _ingredients.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Выберите ингредиент.");

            _ingredients.RemoveAt(index);
        }

        public void SaveIngredients() => _ingredientDao.SaveAll(_ingredients);

        public void LoadIngredients() => _ingredients = _ingredientDao.GetAll();

        public void CreateSalad(string name)
        {
            var salad = new Salad(name.Trim());
            ValidateOrThrow(salad);
            _salads.Add(salad);
        }

        public void CreateSampleSaladWithBuilder()
        {
            Salad sample = new SaladBuilder("Лёгкий овощной")
                .WithVegetable("Огурец", 120, 15, "зелёный")
                .WithVegetable("Помидор", 150, 20, "красный")
                .WithVegetable("Болгарский перец", 80, 27, "жёлтый")
                .WithOtherIngredient("Оливковое масло", 15, 884, IngredientCategory.Масло)
                .Build();

            ValidateOrThrow(sample);
            _salads.Add(sample);
        }

        public void RemoveSalad(int saladIndex)
        {
            if (saladIndex < 0 || saladIndex >= _salads.Count)
                throw new ArgumentOutOfRangeException(nameof(saladIndex), "Выберите салат.");

            _salads.RemoveAt(saladIndex);
        }

        public void AddIngredientToSalad(int saladIndex, int ingredientIndex)
        {
            if (saladIndex < 0 || saladIndex >= _salads.Count)
                throw new ArgumentOutOfRangeException(nameof(saladIndex), "Выберите салат.");
            if (ingredientIndex < 0 || ingredientIndex >= _ingredients.Count)
                throw new ArgumentOutOfRangeException(nameof(ingredientIndex), "Выберите ингредиент.");

            _salads[saladIndex].AddIngredient(_ingredients[ingredientIndex]);
        }

        public void RemoveIngredientFromSalad(int saladIndex, int ingredientIndex)
        {
            if (saladIndex < 0 || saladIndex >= _salads.Count)
                throw new ArgumentOutOfRangeException(nameof(saladIndex), "Выберите салат.");

            Salad salad = _salads[saladIndex];
            if (ingredientIndex < 0 || ingredientIndex >= salad.Ingredients.Count)
                throw new ArgumentOutOfRangeException(nameof(ingredientIndex), "Выберите ингредиент в салате.");

            salad.RemoveIngredientAt(ingredientIndex);
        }

        public void SortSaladVegetables(int saladIndex, SortParameter parameter)
        {
            if (saladIndex < 0 || saladIndex >= _salads.Count)
                throw new ArgumentOutOfRangeException(nameof(saladIndex), "Выберите салат.");

            _salads[saladIndex].SortVegetables(parameter);
        }

        public List<Vegetable> FindVegetablesByCalories(int saladIndex, double minCalories, double maxCalories)
        {
            if (saladIndex < 0 || saladIndex >= _salads.Count)
                throw new ArgumentOutOfRangeException(nameof(saladIndex), "Выберите салат.");

            if (minCalories > maxCalories)
                (minCalories, maxCalories) = (maxCalories, minCalories);

            return _salads[saladIndex].FindVegetablesByCaloriesRange(minCalories, maxCalories);
        }

        public void SaveSalads() => _saladDao.SaveAll(_salads);

        public void LoadSalads() => _salads = _saladDao.GetAll();

        private static void ValidateOrThrow(BusinessObject obj)
        {
            if (!obj.IsValid())
                throw new ArgumentException(string.Join(Environment.NewLine, obj.Errors));
        }
    }
}