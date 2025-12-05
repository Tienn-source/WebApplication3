using Microsoft.AspNetCore.Mvc;
using WebApplication3.Models;


namespace WebApplication3.Controllers
{
    /// <summary>
    /// API quản lý sản phẩm
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private static readonly List<Product> _products = new List<Product>
        {
         
            new Product { Name = "Laptop Gaming X1", Price = 1200.50m },
            new Product { Name = "Bàn phím cơ ZK", Price = 99.00m },
            new Product { Name = "Chuột không dây M30", Price = 25.00m }
        };

        /// <summary>
        /// Lấy danh sách tất cả sản phẩm
        /// </summary>
        /// <returns>Danh sách sản phẩm</returns>
        [HttpGet]
        // Thêm [Authorize] để kiểm tra việc xác thực
        [Microsoft.AspNetCore.Authorization.Authorize]
        [ProducesResponseType(typeof(IEnumerable<Product>), 200)]
        public IEnumerable<Product> GetAll()
        {
            return _products;
        }

        /// <summary>
        /// Thêm sản phẩm mới
        /// </summary>
        /// <param name="product">Thông tin sản phẩm cần thêm</param>
        /// <returns>Sản phẩm sau khi tạo</returns>
        /// <response code="201">Tạo thành công</response>
        /// <response code="400">Dữ liệu không hợp lệ</response>
        [HttpPost]
        [Microsoft.AspNetCore.Authorization.Authorize]
        [ProducesResponseType(typeof(Product), 201)]
        [ProducesResponseType(400)]
        public IActionResult Create([FromBody] Product product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _products.Add(product);

            return Created("", product);
        }
    }
}
