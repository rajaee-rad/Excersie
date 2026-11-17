namespace Excersie.DesignPatterns.Composite;

public abstract class Member
{
    public string Name { get; set; }

    protected Member(string name)
    {
        Name = name;
    }

    public abstract void GiveCoins(int coins);
}