using System.ComponentModel.DataAnnotations;
using ProjectIdeasMini.Data.Enums;
using ProjectIdeasMini.Web.Validation.Text;

namespace ProjectIdeasMini.Web.Models.ProjectIdeas
{
    // ViewModel за формата за добавяне: описва входа от страницата и правилата за валидация.
    public class ProjectIdeaCreateViewModel
    {
        [Display(Name = "Заглавие")]
        [Required(ErrorMessage = "Заглавието е задължително.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Заглавието трябва да е между {2} и {1} символа.")]
        [MinLetters(3)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Категория")]
        [Required(ErrorMessage = "Моля, изберете категория.")]
        public ProjectCategory? Category { get; set; }

        [Display(Name = "Трудност")]
        [Required(ErrorMessage = "Моля, изберете трудност.")]
        public ProjectDifficulty? Difficulty { get; set; }

        [Display(Name = "Приблизителен брой часове")]
        [Required(ErrorMessage = "Броят часове е задължителен.")]
        [Range(1, 1000, ErrorMessage = "Приблизителният брой часове трябва да е между {1} и {2}.")]
        public int? EstimatedHours { get; set; }

        [Display(Name = "Описание")]
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        [StringLength(500, ErrorMessage = "Описанието може да бъде най-много {1} символа.")]
        public string Description { get; set; } = string.Empty;
    }
}
