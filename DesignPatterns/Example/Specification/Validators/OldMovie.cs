using Example.Specification;

namespace Exercise.DesignPatterns.Specification.Validators;

public class OldMovie:Specification<Movie>
{
    public override bool IsSatisfied(Movie entity)
    {
        return entity.ReleaseDate.AddYears(20).Year < DateTime.Today.Year;  
    }
}