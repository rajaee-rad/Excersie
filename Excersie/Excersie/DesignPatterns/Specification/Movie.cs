namespace Excersie.DesignPatterns.Specification;

public class Movie
{
    public string Name { get; set; }
    public DateTime ReleaseDate { get; set; }
    public Rating Rate { get; set; }
    public byte Score { get; set; }
}

public enum Rating
{
    G,
    P,
    PG13,
    R
    
}