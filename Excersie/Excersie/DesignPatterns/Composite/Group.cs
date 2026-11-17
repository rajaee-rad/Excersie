// ReSharper disable All
namespace Excersie.DesignPatterns.Composite;

public class Group:Member
{
    public string Name { get; set; }
   
    public List<Member> Members { get; set; } 
    public Group(string name, params Member[] members):base(name)
    {
        Members = members.ToList();
    }
    public override void GiveCoins(int coins)
    {
        int totalCount = Members.Count;
        int eachShare = coins/totalCount;
        foreach (var member in Members )
        {
            member.GiveCoins(eachShare);
        }

    }
}