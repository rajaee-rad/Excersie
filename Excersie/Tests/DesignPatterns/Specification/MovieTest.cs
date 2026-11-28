using Excersie.DesignPatterns.Specification;
using Excersie.DesignPatterns.Specification.Framework;
using FluentAssertions;

namespace Tests.DesignPatterns.Specification;

public class MovieTest
{
    [Fact]
    public void TestMovie()
    {
        var validation = GetValidator();
        Movie movie = new Movie()
        {
            Rate = Rating.G,
            ReleaseDate = DateTime.Today.AddYears(-1),
            Score = 9
        };
        
        var isValid = validation.IsSatisfied(movie);
        isValid.Should().Be(true);
    }

    private ISpecification<Movie> GetValidator()
    {
        return new PopularMovie()
            .And(new KidsFriendly()
                .And(new OldMovie().Not())
            );

    }
}