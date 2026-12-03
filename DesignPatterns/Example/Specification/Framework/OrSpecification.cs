using Exercise.DesignPatterns.Specification;

namespace Example.Specification.Framework;

public class OrSpecification<T> : Specification<T>
{
   
        public ISpecification<T> Right { get; set; }
        public ISpecification<T> Left { get; set; }
    
        public OrSpecification(ISpecification<T> left, ISpecification<T> right)
        {
            Right = right;
            Left = left;
        }

        public override bool IsSatisfied(T entity)
        {
            return Right.IsSatisfied(entity) || Left.IsSatisfied(entity);
        }
    
}