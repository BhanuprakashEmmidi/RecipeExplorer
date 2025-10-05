using System.Collections.Generic;

namespace RecipeExplorer
{
    public class Recipe
    {
        public string Title { get; set; }
        public string Category { get; set; }
        public string PrepTime { get; set; }
        public string Description { get; set; }
        public List<string> Ingredients { get; set; }
        public string Instructions { get; set; }
        public string ImageName { get; set; }
    }
}
