using System.ComponentModel.DataAnnotations;

namespace Requests.Shared.Common
{
    public enum ImportanceEnum
    {
        [Display(Name = "Необходимо")]
        Necessary = 1,

        [Display(Name = "Срочно")]
        Urgent = 2,

        [Display(Name = "Очень срочно")]
        VeryUrgent = 3,

        [Display(Name = "Сверхсрочно")]
        ExtraUrgent = 5,

        [Display(Name = "Мега-срочно")]
        MegaUrgent = 8,

        [Display(Name = "Бизнес-критично")]
        BusinessCritical = 13,
    }
}
