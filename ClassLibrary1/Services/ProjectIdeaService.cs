using Microsoft.EntityFrameworkCore;
using ProjectIdeasMini.Data.Entities;
using ProjectIdeasMini.Data.Enums;
using ProjectIdeasMini.Data.Services.Dtos;

namespace ProjectIdeasMini.Data.Services
{
    public class ProjectIdeaService : IProjectIdeaService
    {
        private readonly ProjectIdeasDbContext _context;

        public ProjectIdeaService(ProjectIdeasDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProjectIdea>> GetAllAsync(string? searchTitle, ProjectCategory? category)
        {
            var query = _context.ProjectIdeas.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTitle))
            {
                var term = searchTitle.Trim();
                query = query.Where(p => p.Title.Contains(term));
            }

            if (category.HasValue)
            {
                query = query.Where(p => p.Category == category.Value);
            }

            return await query.OrderBy(p => p.Title).ToListAsync();
        }

        public async Task<ProjectIdea?> GetByIdAsync(int id)
        {
            return await _context.ProjectIdeas.FindAsync(id);
        }

        public async Task AddAsync(ProjectIdea projectIdea)
        {
            await _context.ProjectIdeas.AddAsync(projectIdea);
            await _context.SaveChangesAsync();
        }

        // Създава ентитито от DTO и го записва в базата.
        public async Task CreateAsync(ProjectIdeaCreateDto dto)
        {
            var projectIdea = new ProjectIdea
            {
                Title = dto.Title.Trim(),
                Category = dto.Category,
                Difficulty = dto.Difficulty,
                EstimatedHours = dto.EstimatedHours,
                Description = dto.Description?.Trim() ?? string.Empty
            };

            await _context.ProjectIdeas.AddAsync(projectIdea);
            await _context.SaveChangesAsync();
        }

        // Проверява в базата дали вече има идея със същото заглавие.
        public async Task<bool> TitleExistsAsync(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return false;
            }

            var normalized = title.Trim();
            return await _context.ProjectIdeas.AnyAsync(p => p.Title == normalized);
        }

        public async Task UpdateAsync(ProjectIdea projectIdea)
        {
            _context.ProjectIdeas.Update(projectIdea);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var projectIdea = await GetByIdAsync(id);
            if (projectIdea != null)
            {
                _context.ProjectIdeas.Remove(projectIdea);
                await _context.SaveChangesAsync();
            }
        }
    }
}