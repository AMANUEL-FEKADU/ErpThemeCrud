using System.ComponentModel.DataAnnotations; //for the validations
namespace ErpThemeCrud.Models
{
    public class Item
    {
        
        public int Id { get; set; }
        [Required(ErrorMessage ="item name is required")]
        [StringLength(100,MinimumLength =2,ErrorMessage ="name lenght must be between 2 and 100")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage ="category is required")]
        public string Category { get; set; } = string.Empty;

        [Range(0.01,1000000,ErrorMessage ="price must be greater than 1 and under 1 mill")]
        public decimal UnitPrice { get; set; }

        [Range(0,10000,ErrorMessage ="quantity must not be negative")]
        public int Quantity { get; set; }
        public bool IsAvail { get; set; }
    }
}
