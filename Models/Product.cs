using System.ComponentModel.DataAnnotations;

namespace SMT_Lab10_PMS_API.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product title is required.")]
        [StringLength(50)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(50)]
        public string Description { get; set; } = string.Empty;

        [StringLength(255)]
        public string Image { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Price must be zero or greater.")]
        public int Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be zero or greater.")]
        public int Quantity { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Available";
    }
}
