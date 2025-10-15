namespace MovieApp2.Models;
using SQLite;

public class Repository
{
    private readonly SQLiteConnection _database;
    public Repository()
    {
        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "movies.db");
        _database = new SQLiteConnection(dbPath);
        _database.CreateTable<Movie>();
        
    }

    public List<Movie> GetMovies()
    {
        return _database.Query<Movie>("SELECT * from Movie WHERE ID > 2");
        return _database.Table<Movie>().ToList();
        
    }

    public void SaveMoive(Movie movie)
    {
        _database.Insert(movie);
    }
    
}