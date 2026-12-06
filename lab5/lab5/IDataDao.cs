using System.Collections.Generic;

namespace lab5
{
    public interface IIngredientDao
    {
        List<Ingredient> GetAll();
        void SaveAll(List<Ingredient> ingredients);
    }

    public interface ISaladDao
    {
        List<Salad> GetAll();
        void SaveAll(List<Salad> salads);
    }
}