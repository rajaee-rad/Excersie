namespace Example.Visitor;

public interface IVisitor
{
    void Visit(RealState realState);
    void Visit(Car car);
    void Visit(BankAccount bankAccount);
}