using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Plat
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = null!;

        [Range(0, 10000)]
        public decimal Prix { get; set; }

        [StringLength(50)]
        public string? Categorie { get; set; }
    }
}
