
public class Movie {
    public string Type { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public double Rating { get; set; }

    public Movie(string type, string title, string genre, double rating )
    {
        Type = type;
        Title = title;
        Genre = genre;
        Rating = rating;
    }
    
    public Movie(string title) : this()
    {
        Title = title;
    }

    public Movie() : this("No data", "No name" ,"No data", 0 ) {}
    public void PrintInfo()
    {
        Console.WriteLine($"Type: { Type }");
        Console.WriteLine($"Title: { Title }");
        Console.WriteLine($"Genre: { Genre }");
        Console.WriteLine($"Rating: { Rating }/10 \n");
    }

}
