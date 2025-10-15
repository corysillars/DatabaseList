namespace MovieApp2.Views;
public partial class FindPage : ContentPage
{
    public FindPage()
    {
        InitializeComponent();
        Title = "list of movies";
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        var movetemplate = new DataTemplate(typeof(TextCell));
        movetemplate.SetBinding(TextCell.TextProperty,"Title");
        movetemplate.SetBinding(TextCell.DetailProperty,"Rating");

        LstMovies.ItemTemplate = movetemplate;
        LstMovies.ItemsSource = App.MovieList.GetMovies();
    }
}