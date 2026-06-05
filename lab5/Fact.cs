namespace ExpertSystem
{
    public class Fact
    {
        public string Id { get; set; } = "";
        public string Description { get; set; } = "";
        public double Confidence { get; set; } = 1.0;

        // внутреннее поле для движка
        public bool IsKnown { get; set; } = false;
    }
}
