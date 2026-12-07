using ProjectIdeasMini.Data.Entities;
using ProjectIdeasMini.Data.Enums;
using ProjectIdeasMini.Data.Services.Dtos;

namespace ProjectIdeasMini.Data.Services
{
    public interface IProjectIdeaService
    {
        Task<IEnumerable<ProjectIdea>> GetAllAsync(string? searchTitle, ProjectCategory? category);
        Task<ProjectIdea?> GetByIdAsync(int id);
        Task AddAsync(ProjectIdea projectIdea);
        Task CreateAsync(ProjectIdeaCreateDto dto);
        Task<bool> TitleExistsAsync(string title);
        Task UpdateAsync(ProjectIdea projectIdea);
        Task DeleteAsync(int id);
    }
}