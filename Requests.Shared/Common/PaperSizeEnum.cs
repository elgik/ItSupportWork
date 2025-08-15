using System.ComponentModel.DataAnnotations;

namespace Requests.Shared.Common
{
    public enum PaperSizeEnum
    {
        [Display(Name = "A0")]
        A0 = 0,
        [Display(Name = "A1")]
        A1 = 1,
        [Display(Name = "A2")]
        A2 = 2,
        [Display(Name = "A3")]
        A3 = 3,
        [Display(Name = "A4")]
        A4 = 4,
    }
}
