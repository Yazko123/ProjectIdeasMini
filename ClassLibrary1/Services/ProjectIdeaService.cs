using SchollLibraryMini.Web.Models;

namespace SchollLibraryMini.Web.Services;

public class ProjectIdeaService : IProjectIdeaService
{
    private readonly List<ProjectIdea> _ideas = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public IReadOnlyList<string> Categories { get; } = new List<string>
    {
        "Уеб", "Мобилни", "Игри", "Данни и AI", "IoT", "Друго"
    };

    public ProjectIdeaService()
    {
        Add(new ProjectIdea { Title = "Тодо списък", Category = "Уеб", Difficulty = Difficulty.Easy, EstimatedHours = 6, Description = "Уеб приложение за задачи." });
        Add(new ProjectIdea { Title = "Змия", Category = "Игри", Difficulty = Difficulty.Easy, EstimatedHours = 8, Description = "Класическата игра змия." });
        Add(new ProjectIdea { Title = "Умна саксия", Category = "IoT", Difficulty = Difficulty.Hard, EstimatedHours = 40, Description = "Сензор за влага и помпа." });
    }

    public void Add(ProjectIdea idea)
    {
        lock (_lock)
        {
            idea.Id = _nextId++;
            idea.Title = idea.Title.Trim();
            idea.Description = idea.Description.Trim();
            _ideas.Add(idea);
        }
    }

    public IReadOnlyList<ProjectIdea> Search(string? title, string? category)
    {
        lock (_lock)
        {
            IEnumerable<ProjectIdea> query = _ideas;

            if (!string.IsNullOrWhiteSpace(title))
            {
                var term = title.Trim();
                query = query.Where(i => i.Title.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(i => i.Category == category);
            }

            return query.OrderBy(i => i.Title).ToList();
        }
    }
}