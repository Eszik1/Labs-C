using System;

namespace lab5
{
    public class OtherIngredient : Ingredient
    {
        public OtherIngredient() { }

        public OtherIngredient(
            string name,
            double weight,
            double caloriesPer100g,
            IngredientCategory category)
            : base(name, weight, caloriesPer100g)
        {
            Category = category;
        }

        public IngredientCategory Category { get; set; }

        public override void Edit() { }
        

        public static IngredientCategory ReadCategory()
        {
            IngredientCategory[] categories = (IngredientCategory[])Enum.GetValues(typeof(IngredientCategory));
            while (true)
            {
                Console.Write("Выберите категорию (номер): ");
                string? raw = Console.ReadLine();
                if (int.TryParse(raw?.Trim(), out int num) &&
                    num >= 1 &&
                    num <= categories.Length)
                {
                    return categories[num - 1];
                }

                Console.WriteLine("Некорректный ввод.");
            }
        }

        public static void ShowCategoryMenu()
        {
            int index = 1;
            foreach (IngredientCategory category in Enum.GetValues(typeof(IngredientCategory)))
            {
                Console.WriteLine($"{index}. {category}");
                index++;
            }
        }

        public override string ToString() =>
            $"{base.ToString()} (Категория: {Category})";
    }
}