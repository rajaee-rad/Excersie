using Excersie.DesignPatterns.Composite;
using FluentAssertions;

namespace UnitTests.DesignPatterns.Composite;

public class GroupTest
{
    [Fact]
    public void split_coins_to_members_and_sub_groups_equaly()
    {
        
        Individual avraham = new Individual("Avraham");
        Individual sam = new Individual("Sam");
        Group group3 = new Group("Group3")
        {
            Members = {avraham, sam}
        };
        
        
        Individual ali = new Individual("Ali");
        Group group1 = new Group("Group1")
        {
            Members = {ali, group3}
         
        };
        
        group1.GiveCoins(600);
        ali.Coins.Should().Be(300);
        avraham.Coins.Should().Be(150);
        sam.Coins.Should().Be(150);

    }
}