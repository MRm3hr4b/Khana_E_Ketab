using System.ComponentModel.DataAnnotations;

namespace Khana_E_Ketab.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        public bool IsPublished { get; set; }

        [Required]
        [MaxLength(250)]
        public string Title { get; set; }

        [MaxLength(200)]
        public string Author { get; set; }

        [MaxLength(20)]
        public string ISBN { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public DateTime? PublishedDate { get; set; }

        public string? CoverImageUrl { get; set; }

        public string? BookFileUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}