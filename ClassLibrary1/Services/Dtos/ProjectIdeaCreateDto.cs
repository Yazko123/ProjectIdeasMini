using ProjectIdeasMini.Data.Enums;

namespace ProjectIdeasMini.Data.Services.Dtos
{
    // Входен DTO: пренася данните за добавяне на нова идея от Web към сервиза.
    public class ProjectIdeaCreateDto
    {
        public string Title { get; set; } = string.Empty;

        public ProjectCategory Category { get; set; }

        public ProjectDifficulty Difficulty { get; set; }

        public int EstimatedHours { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}
