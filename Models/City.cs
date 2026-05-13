using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TouristGuide.Models
{
    public class City
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Название города")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Регион")]
        public string Region { get; set; } = string.Empty;

        [Display(Name = "Население")]
        public int Population { get; set; }

        [Display(Name = "История города")]
        public string History { get; set; } = string.Empty;

        [Display(Name = "Фото города")]
        public string PhotoUrl { get; set; } = string.Empty;

        [Display(Name = "Герб города")]
        public string CoatOfArmsUrl { get; set; } = string.Empty;

        public List<Attraction> Attractions { get; set; } = new();
    }
}