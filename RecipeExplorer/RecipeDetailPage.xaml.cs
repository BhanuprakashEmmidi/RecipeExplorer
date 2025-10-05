namespace RecipeExplorer
{
    public partial class RecipeDetailPage : ContentPage
    {
        public RecipeDetailPage(Recipe item)
        {
            InitializeComponent();

            RecipeImage.Source = item.ImageName;
            LblTitle.Text = item.Title;
            LblCategory.Text = $"Category: {item.Category}";
            LblPrepTime.Text = $"Prep Time: {item.PrepTime}";
            LblDescription.Text = item.Description;
            LblIngredients.Text = string.Join(", ", item.Ingredients);
            LblInstructions.Text = item.Instructions;
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
