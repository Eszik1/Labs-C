using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace lab5
{
    public enum SortParameter
    {
        TotalCalories = 1,
        CaloriesPer100g = 2,
        Weight = 3
    }

    public class Salad : BusinessObject
    {
        public Salad()
        {
            AddRule(new RequiredStringRule(nameof(Name), "Название салата обязательно."));
            Ingredients = new List<Ingredient>();
        }

        public Salad(string name) : this()
        {
            Name = name;
        }

        public string Name { get; set; } = string.Empty;
        public List<Ingredient> Ingredients { get; set; }

        [XmlIgnore]
        public double TotalCalories => Ingredients.Sum(ingredient => ingredient.TotalCalories);

        [XmlIgnore]
        public double TotalWeight => Ingredients.Sum(ingredient => ingredient.Weight);

        public void AddIngredient(Ingredient ingredient)
        {
            if (ingredient != null)
            {
                Ingredients.Add(ingredient);
            }
        }

        public void RemoveIngredientAt(int index)
        {
            if (index >= 0 && index < Ingredients.Count)
            {
                Ingredients.RemoveAt(index);
            }
        }

        public void SortVegetables(SortParameter parameter)
        {
            List<Vegetable> vegetables = Ingredients.OfType<Vegetable>().ToList();
            if (vegetables.Count == 0)
            {
                return;
            }

            List<Vegetable> sortedVegetables = parameter switch
            {
                SortParameter.CaloriesPer100g => vegetables.OrderBy(v => v.CaloriesPer100g).ToList(),
                SortParameter.Weight => vegetables.OrderBy(v => v.Weight).ToList(),
                _ => vegetables.OrderBy(v => v.TotalCalories).ToList()
            };

            Queue<Vegetable> queue = new Queue<Vegetable>(sortedVegetables);
            for (int i = 0; i < Ingredients.Count; i++)
            {
                if (Ingredients[i] is Vegetable)
                {
                    Ingredients[i] = queue.Dequeue();
                }
            }
        }

        public List<Vegetable> FindVegetablesByCaloriesRange(double minCalories, double maxCalories)
        {
            return Ingredients
                .OfType<Vegetable>()
                .Where(v => v.TotalCalories >= minCalories && v.TotalCalories <= maxCalories)
                .ToList();
        }

        public override string ToString() =>
            $"{Name} — {Ingredients.Count} ингредиентов, {TotalWeight:F1} г, {TotalCalories:F1} ккал";
    }
}