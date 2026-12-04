namespace Example.Visitor.Base;

public class MonthlyIncomeVisitor:IVisitor
{
    pub
    public void Visit(RealState realState)
    {
        
    }

    public void Visit(Car car)
    {
        throw new NotImplementedException();
    }

    public void Visit(BankAccount bankAccount)
    {
        throw new NotImplementedException();
    }
}