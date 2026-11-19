using System.ComponentModel.DataAnnotations;

namespace ProjectIdeasMini.Data.Enums
{
    public enum ProjectDifficulty
    {
        [Display(Name = "Лесна")]
        Easy,

        [Display(Name = "Средна")]
        Medium,

        [Display(Name = "Трудна")]
        Hard,

        [Display(Name = "Експертна")]
        Expert
    }
}
