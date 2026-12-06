using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace lab5
{
    public sealed class IngredientDao : IIngredientDao
    {
        private readonly string _filePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ingredients.xml");

        public List<Ingredient> GetAll()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Ingredient>();
            }

            var serializer = new XmlSerializer(typeof(List<Ingredient>));
            using var stream = new FileStream(_filePath, FileMode.Open);
            return (List<Ingredient>?)serializer.Deserialize(stream) ?? new List<Ingredient>();
        }

        public void SaveAll(List<Ingredient> ingredients)
        {
            var serializer = new XmlSerializer(typeof(List<Ingredient>));
            using var stream = new FileStream(_filePath, FileMode.Create);
            serializer.Serialize(stream, ingredients);
        }
    }

    public sealed class SaladDao : ISaladDao
    {
        private readonly string _filePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "salads.xml");

        public List<Salad> GetAll()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Salad>();
            }

            var serializer = new XmlSerializer(typeof(List<Salad>));
            using var stream = new FileStream(_filePath, FileMode.Open);
            return (List<Salad>?)serializer.Deserialize(stream) ?? new List<Salad>();
        }

        public void SaveAll(List<Salad> salads)
        {
            var serializer = new XmlSerializer(typeof(List<Salad>));
            using var stream = new FileStream(_filePath, FileMode.Create);
            serializer.Serialize(stream, salads);
        }
    }
}