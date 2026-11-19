using System.ComponentModel.DataAnnotations;

namespace ProjectIdeasMini.Data.Enums
{
    public enum ProjectCategory
    {
        [Display(Name = "Уеб разработка")]
        WebDevelopment,

        [Display(Name = "Мобилно приложение")]
        MobileApp,

        [Display(Name = "Десктоп приложение")]
        DesktopApp,

        [Display(Name = "Разработка на игри")]
        GameDevelopment,

        [Display(Name = "Анализ на данни")]
        DataScience,

        [Display(Name = "Друго")]
        Other
    }
}
