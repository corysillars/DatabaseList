using MovieApp2.Models;

namespace MovieApp2.Views;
public partial class AddPage : ContentPage
{
    public AddPage()
    {
        InitializeComponent();
        Title = "Add New Movie";
    }
    private void Add_OnClicked(object sender, EventArgs e)
    {
        var newMovie = new Movie();
        newMovie.Title = txtTitle.Text;
        newMovie.Rating = txtRating.Text;
                            
        App.MovieList.SaveMoive(newMovie);

        txtTitle.Text = "";
        txtRating.Text = "";
    }
}