using Exercise.DesignPatterns.Specification;

namespace Example.Specification.Framework;

public class NotSpecification<T>:Specification<T>
{
   
        public ISpecification<T> Target { get; set; }
        
    
        public NotSpecification(ISpecification<T> target)
        {
            Target = target;
            
        }

        public override bool IsSatisfied(T entity)
        {
            return !Target.IsSatisfied(entity);
        }
    
}