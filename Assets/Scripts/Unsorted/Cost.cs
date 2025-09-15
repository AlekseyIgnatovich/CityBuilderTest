namespace Domain.Models
{
    public class Cost
    {
        public int Gold { get; }

        public Cost(int gold) => Gold = gold;

        public bool CanAfford(int currentGold) => currentGold >= Gold;
    }
}