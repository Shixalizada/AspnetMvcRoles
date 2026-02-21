using System.ComponentModel.DataAnnotations;

namespace AspnetMvcAuth.Models.Entities
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, 10000)]
        public decimal Price { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Məhsulu yaradan istifadəçi
        public string? CreatedById { get; set; }
        public virtual ApplicationUser? CreatedBy { get; set; }
    }
}