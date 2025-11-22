using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Serveur
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = null!;

        [EmailAddress]
        [StringLength(200)]
        public string? Email { get; set; }

        [Phone]
        [StringLength(50)]
        public string? Telephone { get; set; }
    }
}
