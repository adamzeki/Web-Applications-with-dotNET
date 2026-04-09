using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace List_12.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MinLength(3, ErrorMessage = "Enter a name longer than {1}")]
        [MaxLength(100, ErrorMessage = "Enter a name shorter than {1}")]
        public string Name { get; set; }
        [JsonIgnore]
        public ICollection<Article>? Articles { get; set; }
    }
}
