using System.ComponentModel.DataAnnotations;

namespace IPOdev.DAL.Entities
{
    public class Slider
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Image { get; set; }

    }
}
