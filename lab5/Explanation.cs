namespace ExpertSystem
{
    public class Explanation
    {
        public string FactId { get; set; } = "";
        public string RuleId { get; set; } = "";
        public List<string> UsedFacts { get; set; } = new();
    }
}
