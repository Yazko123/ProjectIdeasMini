using SchollLibraryMini.Web.Models;

namespace SchollLibraryMini.Web.Services;

public interface IProjectIdeaService
{
    IReadOnlyList<string> Categories { get; }
    IReadOnlyList<ProjectIdea> Search(string? title, string? category);
    void Add(ProjectIdea idea);
}