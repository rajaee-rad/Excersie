namespace Excersie.DesignPatterns.Composite;


    public class Individual: Member
    {
        public string Name { get; set; }
        public long Coins { get; set; }

        public Individual(string name):base(name)
        {
        }
        public override void  GiveCoins(int coins)
        {
            Coins =  coins;
        }
    }
