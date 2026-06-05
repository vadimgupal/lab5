using System.Collections.Generic;

namespace ExpertSystem
{
    public class KnowledgeBase
    {
        public Dictionary<string, Fact> Facts { get; set; } = new();
        public List<Rule> Rules { get; set; } = new();
    }
}
