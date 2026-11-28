namespace Excersie.DesignPatterns.Specification;

public interface ISpecification<T>
{
    bool IsSatisfied(T entity);
}