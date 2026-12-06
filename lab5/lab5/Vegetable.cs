using System;

namespace lab5
{
    public class Vegetable : Ingredient
    {
        public Vegetable() { }

        public Vegetable(string name, double weight, double caloriesPer100g, string color)
            : base(name, weight, caloriesPer100g)
        {
            Color = color;
        }

        public string Color { get; set; } = string.Empty;

        public override void Edit() { }
       

        public override string ToString() =>
            $"{base.ToString()} (Овощ, цвет: {Color})";
    }
}