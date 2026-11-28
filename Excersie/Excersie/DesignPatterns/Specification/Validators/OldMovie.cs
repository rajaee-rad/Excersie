namespace Excersie.DesignPatterns.Specification;

public class OldMovie:Specification<Movie>
{
    public override bool IsSatisfied(Movie entity)
    {
        return entity.ReleaseDate.AddYears(20).Year < DateTime.Today.Year;  
    }
}