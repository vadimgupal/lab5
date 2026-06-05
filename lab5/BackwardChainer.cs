using System;
using System.Collections.Generic;
using System.Linq;

namespace ExpertSystem
{
    public class BackwardNode
    {
        public string GoalFactId { get; set; } = "";
        public List<Rule> CandidateRules { get; set; } = new();
        public int CurrentRuleIndex { get; set; } = 0;
        public List<string> NeededFactsForCurrentRule { get; set; } = new();
        public int CurrentNeededIndex { get; set; } = 0;
    }

    public class BackwardResultExplanation
    {
        public List<Rule> UsedRules { get; set; } = new();
    }

    public class BackwardChainer
    {
        private readonly KnowledgeBase _kb;

        public BackwardChainer(KnowledgeBase kb)
        {
            _kb = kb;
        }

        public BackwardResultExplanation? Prove(string targetFactId, int maxDepth = 1000)
        {
            var stack = new Stack<BackwardNode>();
            var usedRules = new HashSet<string>();
            var pathFacts = new HashSet<string>();

            var rootNode = CreateNodeForGoal(targetFactId);
            if (rootNode == null)
            {
                Console.WriteLine("Цель недостижима: нет правил и факт неизвестен.");
                return null;
            }

            stack.Push(rootNode);
            pathFacts.Add(targetFactId);

            while (stack.Count > 0 && stack.Count < maxDepth)
            {
                var node = stack.Peek();

                if (_kb.Facts.TryGetValue(node.GoalFactId, out var knownFact) && knownFact.IsKnown)
                {
                    stack.Pop();
                    pathFacts.Remove(node.GoalFactId);
                    continue;
                }

                if (node.CurrentRuleIndex >= node.CandidateRules.Count)
                {
                    Console.WriteLine($"Не удалось вывести факт {node.GoalFactId}");
                    return null;
                }

                var rule = node.CandidateRules[node.CurrentRuleIndex];

                if (node.NeededFactsForCurrentRule.Count == 0)
                {
                    node.NeededFactsForCurrentRule = rule.If.ToList();
                    node.CurrentNeededIndex = 0;
                }

                if (node.CurrentNeededIndex >= node.NeededFactsForCurrentRule.Count)
                {
                    usedRules.Add(rule.Id);

                    if (!_kb.Facts.ContainsKey(node.GoalFactId))
                    {
                        _kb.Facts[node.GoalFactId] = new Fact
                        {
                            Id = node.GoalFactId,
                            Description = $"Выведенный факт {node.GoalFactId}",
                            IsKnown = true,
                            Confidence = rule.Confidence
                        };
                    }
                    else
                    {
                        var fgoal = _kb.Facts[node.GoalFactId];
                        fgoal.IsKnown = true;
                        fgoal.Confidence = Math.Max(fgoal.Confidence, rule.Confidence);
                    }

                    stack.Pop();
                    pathFacts.Remove(node.GoalFactId);

                    if (stack.Count == 0)
                    {
                        return new BackwardResultExplanation
                        {
                            UsedRules = _kb.Rules.Where(r => usedRules.Contains(r.Id)).ToList()
                        };
                    }

                    continue;
                }

                var neededFactId = node.NeededFactsForCurrentRule[node.CurrentNeededIndex];

                if (_kb.Facts.TryGetValue(neededFactId, out var nf) && nf.IsKnown)
                {
                    node.CurrentNeededIndex++;
                    continue;
                }

                if (pathFacts.Contains(neededFactId))
                {
                    Console.WriteLine($"Обнаружен цикл на факте {neededFactId}, пробуем другое правило.");
                    node.CurrentRuleIndex++;
                    node.NeededFactsForCurrentRule.Clear();
                    node.CurrentNeededIndex = 0;
                    continue;
                }

                var subNode = CreateNodeForGoal(neededFactId);
                if (subNode == null)
                {
                    node.CurrentRuleIndex++;
                    node.NeededFactsForCurrentRule.Clear();
                    node.CurrentNeededIndex = 0;
                }
                else
                {
                    stack.Push(subNode);
                    pathFacts.Add(neededFactId);
                }
            }

            Console.WriteLine("Достигнута максимальная глубина или стек переполнен.");
            return null;
        }

        private BackwardNode? CreateNodeForGoal(string factId)
        {
            var candidates = _kb.Rules.Where(r => r.Then == factId).ToList();

            if ((!_kb.Facts.ContainsKey(factId) || !_kb.Facts[factId].IsKnown) && candidates.Count == 0)
                return null;

            return new BackwardNode
            {
                GoalFactId = factId,
                CandidateRules = candidates
            };
        }

        public void PrintExplanation(BackwardResultExplanation result)
        {
            Console.WriteLine("Использованные правила для вывода цели (в порядке как есть в списке):");
            foreach (var rule in result.UsedRules)
            {
                Console.WriteLine($"{rule.Id}: {rule.Description}");
                Console.WriteLine($"  IF {string.Join(", ", rule.If)} THEN {rule.Then}");
                Console.WriteLine();
            }
        }
    }
}
