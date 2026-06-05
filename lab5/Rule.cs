using System.Collections.Generic;

namespace ExpertSystem
{
    public class Rule
    {
        public string Id { get; set; } = "";
        public List<string> If { get; set; } = new();
        public string Then { get; set; } = "";
        public string Description { get; set; } = "";
        public double Confidence { get; set; } = 1.0;
    }
}
