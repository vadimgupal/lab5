using System.Text.Json;

namespace ExpertSystem
{
    public static class KnowledgeLoader
    {
        public static KnowledgeBase Load(string path)
        {
            var json = File.ReadAllText(path);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var kb = JsonSerializer.Deserialize<KnowledgeBase>(json, options);
            return kb ?? new KnowledgeBase();
        }
    }
}
