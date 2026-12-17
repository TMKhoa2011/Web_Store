using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web_Store.AppData;
using Web_Store.Models;

namespace Web_Store.Controllers
{
    public class ProductController : Controller
    {
        private readonly Appdbcontext _context;

        public ProductController(Appdbcontext context)
        {
            _context = context;
        }

        // Hiển thị danh sách sản phẩm (hỗ trợ lọc tùy chọn theo categoryId)
        public async Task<IActionResult> Index(int? categoryId)
        {
            var query = _context.Products.AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            List<Product> products = await query.ToListAsync();
            return View("Listpro", products);
        }

        // Lọc danh sách sản phẩm theo mã danh mục (CategoryId)
        public async Task<IActionResult> Listpro(int id)
        {
            List<Product> listpro = await _context.Products
                                                  .Where(p => p.CategoryId == id)
                                                  .ToListAsync();
            return View("Listpro", listpro);
        }

        // Xem chi tiết sản phẩm
        public async Task<IActionResult> Detail(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View("productdetail", product);
        }
    }
}
