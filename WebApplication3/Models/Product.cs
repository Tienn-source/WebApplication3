using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models
{
    /// <summary>
    /// Thông tin sản phẩm
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Tên của sản phẩm
        /// </summary>
        [Required]
        [MaxLength(50)]
        [Display(Description = "Tên đầy đủ của sản phẩm")]
        public string Name { get; set; }

        /// <summary>
        /// Giá bán
        /// </summary>
        [Range(0, 9999)]
        [Display(Description = "Giá bán")]
        public decimal Price { get; set; }
    }
}
