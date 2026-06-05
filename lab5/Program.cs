using ExpertSystem;

namespace lab5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string kbPath = Path.Combine(AppContext.BaseDirectory, "knowledge.json");
            if (!File.Exists(kbPath))
            {
                Console.WriteLine("Файл knowledge.json не найден. Поместите его рядом с exe.");
                return;
            }

            var kb = KnowledgeLoader.Load(kbPath);
            Console.WriteLine("База знаний загружена.");
            Console.WriteLine($"Фактов: {kb.Facts.Count}, правил: {kb.Rules.Count}");
            Console.WriteLine();

            while (true)
            {
                Console.WriteLine("Меню:");
                Console.WriteLine("1) Показать список фактов");
                Console.WriteLine("2) Прямой вывод");
                Console.WriteLine("3) Обратный вывод");
                Console.WriteLine("0) Выход");
                Console.Write("Выбор: ");
                var choice = Console.ReadLine();

                if (choice == "0") break;

                switch (choice)
                {
                    case "1":
                        ShowFacts(kb);
                        break;
                    case "2":
                        RunForward(kb);
                        break;
                    case "3":
                        RunBackward(kb);
                        break;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static void ShowFacts(KnowledgeBase kb)
        {
            Console.WriteLine("Факты:");
            foreach (var f in kb.Facts.Values.OrderBy(f => f.Id))
            {
                Console.WriteLine($"{f.Id}: {f.Description} (известен: {f.IsKnown}, уверенность: {f.Confidence:0.00})");
            }
        }

        static void RunForward(KnowledgeBase kb)
        {
            Console.WriteLine("Введите id известных фактов через запятую (например: f1,f2,f15):");
            var line = Console.ReadLine() ?? "";
            var ids = line.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var fc = new ForwardChainer(kb);
            fc.InitializeKnownFacts(ids);

            Console.Write("Введите целевой факт (или оставьте пустым, чтобы просто вывести всё): ");
            var target = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(target))
                target = null;

            bool success = fc.Run(target);

            Console.WriteLine();
            Console.WriteLine("Результат прямого вывода:");
            foreach (var f in kb.Facts.Values.Where(f => f.IsKnown))
            {
                Console.WriteLine($"{f.Id}: {f.Description} (confidence: {f.Confidence:0.00})");
            }

            if (target != null)
            {
                Console.WriteLine();
                Console.WriteLine(success
                    ? $"Целевой факт {target} был выведен."
                    : $"Целевой факт {target} НЕ был выведен.");
                if (success)
                {
                    Console.WriteLine();
                    fc.PrintExplanationFor(target);
                }
            }
        }

        static void RunBackward(KnowledgeBase kb)
        {
            Console.WriteLine("Введите id уже известных фактов через запятую (например: f1,f2):");
            var line = Console.ReadLine() ?? "";
            var ids = line.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var f in kb.Facts.Values)
                f.IsKnown = false;
            foreach (var id in ids)
                if (kb.Facts.TryGetValue(id, out var fact))
                    fact.IsKnown = true;

            Console.Write("Введите целевой факт, который хотите доказать (например: f151): ");
            var target = Console.ReadLine() ?? "";

            var bc = new BackwardChainer(kb);
            var result = bc.Prove(target);

            if (result == null)
            {
                Console.WriteLine("Цель доказать не удалось.");
            }
            else
            {
                Console.WriteLine($"Цель {target} доказана.");
                Console.WriteLine();
                bc.PrintExplanation(result);
            }
        }
    }
}
/*
 * глубина 4:
 * известные факты: f1,f3,f8
 * целевой: f161
 * 
 * глубина 6:
 * известные факты: f7,f28,f34,f16,f22,f35,f46
 * целевой: f170
 * 
 * для иллюстрации обработки циклов я добавил факты fc1, fc2 и правила 
 * rc1 (выводит fc2 из fc1), rc2(выводит fc1 из fc2)
 * чтобы убедиться в корректности обработки циклов достаточно запустить алгоритм
 * обратного вывода без извесных фактов с целевым фактом fc1 или fc2
 * 
 * где какой алгоритм эффективнее
 * 1) обратный вывод эффективнее прямого
 * в данном случае мы можем просто ввести вот такие входные данные:
 * Известные факты: f7,f28,f34,f16,f22,f35,f46
 * Цель: f170
 * в данном случае у нас глубина решения 6 и обратный вывод будет рассматривать только нужные продукции
 * в то время как прямой вывод будет проверять все выводимые правила
 * 2) прямой вывод эффективнее обратного
 * в этом случае нам подойдут любые входные данные где у нас нет целевого факта
 * то есть пользователь скажет, у меня вот такие симптомы, что это может быть
 */