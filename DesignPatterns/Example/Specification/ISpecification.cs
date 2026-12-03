namespace Example.Specification;

public interface ISpecification<T>
{
    bool IsSatisfied(T entity);
}