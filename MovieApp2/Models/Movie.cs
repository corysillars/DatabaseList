namespace MovieApp2.Models;
using SQLite;

public class Movie
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }
    public string Title { get; set; }
    public string Rating { get; set; }
}