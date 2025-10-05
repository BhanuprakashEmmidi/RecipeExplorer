using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;

namespace RecipeExplorer
{
    public partial class RecipesPage : ContentPage
    {
        public List<Recipe> recipesList = new List<Recipe>()
        {
            new Recipe {
                Title = "Veggie Stir-Fry",
                ImageName = "apple.png",
                Category = "Asian",
                PrepTime = "20 min",
                Description = "A quick and healthy stir fry with colorful vegetables.",
                Ingredients = new List<string>{ "Broccoli","Carrots","Bell pepper","Garlic","Soy sauce" },
                Instructions = "Heat oil, add garlic and veggies, stir fry for 5 minutes, add soy sauce and serve."
            },

            new Recipe {
                Title = "Pasta Pesto",
                ImageName = "mango.png",
                Category = "Italian",
                PrepTime = "25 min",
                Description = "Creamy pasta tossed with basil pesto sauce.",
                Ingredients = new List<string>{ "Pasta","Pesto","Cream","Parmesan" },
                Instructions = "Boil pasta, mix with pesto and cream, sprinkle parmesan and serve."
            },

            new Recipe {
                Title = "Blueberry Pancakes",
                ImageName = "strawberry.png",
                Category = "Breakfast",
                PrepTime = "20 min",
                Description = "Soft, fluffy pancakes filled with blueberries.",
                Ingredients = new List<string>{ "Flour","Milk","Egg","Blueberries" },
                Instructions = "Mix batter, fold in blueberries, cook on pan until golden brown."
            },

            new Recipe {
                Title = "Quinoa Salad",
                ImageName = "banana.png",
                Category = "Salad",
                PrepTime = "15 min",
                Description = "Light quinoa salad with fresh veggies and lemon dressing.",
                Ingredients = new List<string>{ "Quinoa","Tomatoes","Cucumber","Lemon" },
                Instructions = "Toss all ingredients with lemon juice and olive oil."
            },

            new Recipe {
                Title = "Chocolate Lava Cake",
                ImageName = "watermelon.png",
                Category = "Dessert",
                PrepTime = "30 min",
                Description = "Warm cake with a soft chocolate center.",
                Ingredients = new List<string>{ "Chocolate","Butter","Sugar","Eggs" },
                Instructions = "Bake for 12 minutes until edges set but center remains molten."
            }
        };

        public RecipesPage()
        {
            InitializeComponent();
            LvRecipes.ItemsSource = recipesList;
        }

        private void LvRecipes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = e.CurrentSelection.FirstOrDefault() as Recipe;
            if (selectedItem == null) return;

            Navigation.PushAsync(new RecipeDetailPage(selectedItem));
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}
