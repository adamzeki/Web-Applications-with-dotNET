using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace List_10.Models
{
    public class Article
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MinLength(3, ErrorMessage = "Enter a name longer than {1}")]
        [MaxLength(100, ErrorMessage = "Enter a name shorter than {1}")]
        public string Name { get; set; }
        [Required]
        [Range(0, 99999, ErrorMessage = "Enter a value greater than {1} and lesser than {2}")]
        public float Price { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
        public string? ImagePath { get; set; }

    }
}
