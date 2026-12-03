using Example.Specification;

namespace Exercise.DesignPatterns.Specification.Validators;

public class  PopularMovie:Specification<Movie>
{
    
    public override bool IsSatisfied(Movie entity)
    {
        return (entity.Score > 8); 
    }
}