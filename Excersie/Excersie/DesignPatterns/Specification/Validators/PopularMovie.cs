namespace Excersie.DesignPatterns.Specification;

public class  PopularMovie:Specification<Movie>
{
    
    public override bool IsSatisfied(Movie entity)
    {
        return (entity.Score > 8); 
    }
}