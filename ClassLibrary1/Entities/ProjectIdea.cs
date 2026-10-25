using System.ComponentModel.DataAnnotations;
using ProjectIdeasMini.Data.Enums;

namespace ProjectIdeasMini.Data.Entities
{
    public class ProjectIdea
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Заглавието е задължително.")]
        [StringLength(100, ErrorMessage = "Заглавието не може да надвишава 100 символа.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Моля, изберете категория.")]
        public ProjectCategory Category { get; set; }

        [Required(ErrorMessage = "Моля, изберете трудност.")]
        public ProjectDifficulty Difficulty { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Приблизителният брой часове трябва да бъде положително число.")]
        public int EstimatedHours { get; set; }

        [StringLength(500, ErrorMessage = "Описанието е твърде дълго (максимум 500 символа).")]
        public string Description { get; set; } = string.Empty;
    }
}