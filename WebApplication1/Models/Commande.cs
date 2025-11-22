using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Commande
    {
        public int Id { get; set; }

        [Required]
        public int Table { get; set; }

        [Required]
        [ForeignKey("Serveur")]
        public int ServeurId { get; set; }

        public Serveur? Serveur { get; set; }

        [Range(0, 100000)]
        public decimal Total { get; set; }
    }
}
