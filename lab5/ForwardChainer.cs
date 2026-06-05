namespace ExpertSystem
{
    public class ForwardChainer
    {
        private readonly KnowledgeBase _kb;
        public List<Explanation> Explanations { get; } = new();

        public ForwardChainer(KnowledgeBase kb)
        {
            _kb = kb;
        }

        public void InitializeKnownFacts(IEnumerable<string> knownFactIds)
        {
            foreach (var f in _kb.Facts.Values)
                f.IsKnown = false;

            foreach (var id in knownFactIds)
                if (_kb.Facts.TryGetValue(id, out var fact))
                    fact.IsKnown = true;
        }

        public bool Run(string? targetFactId = null, int maxIterations = 1000)
        {
            bool changed = true;
            int iterations = 0;

            while (changed && iterations < maxIterations)
            {
                iterations++;
                changed = false;

                foreach (var rule in _kb.Rules)
                {
                    if (!_kb.Facts.ContainsKey(rule.Then))
                    {
                        _kb.Facts[rule.Then] = new Fact
                        {
                            Id = rule.Then,
                            Description = $"Выведенный факт {rule.Then}",
                            Confidence = 0.0,
                            IsKnown = false
                        };
                    }

                    var thenFact = _kb.Facts[rule.Then];
                    if (thenFact.IsKnown)
                        continue;

                    var preconds = new List<Fact>();
                    bool allKnown = true;
                    foreach (var fid in rule.If)
                    {
                        if (!_kb.Facts.TryGetValue(fid, out var f) || !f.IsKnown)
                        {
                            allKnown = false;
                            break;
                        }
                        preconds.Add(f);
                    }
                    if (!allKnown) continue;

                    double newConf = preconds.Min(f => f.Confidence);
                    newConf = Math.Min(newConf, rule.Confidence);

                    thenFact.IsKnown = true;
                    thenFact.Confidence = Math.Max(thenFact.Confidence, newConf);

                    Explanations.Add(new Explanation
                    {
                        FactId = rule.Then,
                        RuleId = rule.Id,
                        UsedFacts = preconds.Select(f => f.Id).ToList()
                    });

                    changed = true;

                    if (targetFactId != null && rule.Then == targetFactId)
                        return true;
                }
            }

            if (targetFactId == null) return true;
            return _kb.Facts.TryGetValue(targetFactId, out var tf) && tf.IsKnown;
        }

        public void PrintExplanationFor(string factId)
        {
            Console.WriteLine($"Объяснение для факта {factId}:");

            var stack = new Stack<string>();
            var visited = new HashSet<string>();
            stack.Push(factId);

            while (stack.Count > 0)
            {
                var cur = stack.Pop();
                if (visited.Contains(cur)) continue;
                visited.Add(cur);

                var expl = Explanations.FirstOrDefault(e => e.FactId == cur);
                if (expl == null) continue;

                var rule = _kb.Rules.First(r => r.Id == expl.RuleId);

                Console.WriteLine();
                Console.WriteLine($"Факт {expl.FactId} выведен правилом {expl.RuleId}");
                Console.WriteLine($"  Правило: {rule.Description}");
                Console.WriteLine($"  Использованы факты: {string.Join(", ", expl.UsedFacts)}");

                foreach (var pf in expl.UsedFacts)
                    stack.Push(pf);
            }
        }
    }
}
