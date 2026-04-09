namespace List_10.Models
{
    public class StoreViewModel
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Article> Articles { get; set; }
        public int? SelectedCategoryId { get; set; }
    }
}
