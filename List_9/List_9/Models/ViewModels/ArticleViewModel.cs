using System.ComponentModel.DataAnnotations;

namespace List_9.Models.ViewModels
{
    public enum Category { Electronics, Tools, Clothes, Furniture}
    public class ArticleViewModel
    {
        public int Id { get; set; }
        [Required]
        [MinLength(1, ErrorMessage ="Name is too short")]
        [MaxLength(40, ErrorMessage = "Name is too long")]
        public string Name { get; set; }
        [Required]
        [Range(0, 999999, ErrorMessage = "Enter a value greater than {1} and lesser than {2}")]
        public float Price { get; set; }
        [DataType(DataType.Date)]
        [Required]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime Expiration { get; set; }
        [Required]
        public Category Category { get; set; }

        public ArticleViewModel()
        {

        }

        public ArticleViewModel(int id, string name, float price, DateTime expiration, Category category)
        {
            Id = id;
            Name = name;
            Price = price;
            Expiration = expiration;
            Category = category;
        }
    }
}
