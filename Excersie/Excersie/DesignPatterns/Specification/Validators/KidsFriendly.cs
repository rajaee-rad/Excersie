namespace Excersie.DesignPatterns.Specification;

public class KidsFriendly:Specification<Movie>
{
    public override bool IsSatisfied(Movie entity)
    {
        return entity.Rate == Rating.G;
    }
}