using System.ComponentModel.DataAnnotations;

namespace ErpThemeCrud.DTO
{
    public class ItemDTO
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "string lenght must be between 2 and 100")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage ="category is required")]
        public string Category { get; set; } = string.Empty;

        [Range(0,10000,ErrorMessage ="quantity cant be negative")]
        public int Quantity { get; set; }

        [Range(0.01,1000000,ErrorMessage ="price must be greater than zero and less than mill")]
        public decimal UnitPrice { get; set; }

        public bool IsAvail { get; set; }


    }
}
