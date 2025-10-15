using MovieApp2.Models; 
namespace MovieApp2;

public partial class App : Application
{
    public static Repository MovieList;
    
    public App()
    {
        InitializeComponent();
        MovieList = new Repository();

        MainPage = new AppShell();
    }
}