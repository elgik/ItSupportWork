using System.ComponentModel.DataAnnotations;

namespace Requests.ItSupport.Domain.Kanban
{
    public enum ComplexityEnum
    {
        [Display(Name = "Самокат")]
        Scooter = 1,

        [Display(Name = "Велосипед")]
        Bicycle = 2,

        [Display(Name = "Мопед")]
        Moto = 3,

        [Display(Name = "Машина")]
        Car = 5,

        [Display(Name = "Самолет")]
        Plane = 8,

        [Display(Name = "Ракета")]
        Rocket = 13
    }
}
