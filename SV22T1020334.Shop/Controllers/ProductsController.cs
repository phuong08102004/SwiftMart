using Microsoft.AspNetCore.Mvc;
using SV22T1020334.BusinessLayers;
using SV22T1020334.Models.Catalog;
using SV22T1020334.Models.Common;
using System.Buffers;

namespace SV22T1020334.Shop.Controllers
{
    /// <summary>
    /// Controller xử lý việc tìm kiếm, lọc và xem chi tiết sản phẩm cho khách hàng
    /// </summary>
    public class ProductsController : Controller
    {
        /// <summary>
        /// Hiển thị danh sách sản phẩm với các tính năng lọc, tìm kiếm và phân trang
        /// </summary>
        /// <param name="input">Đối tượng chứa các điều kiện lọc (Tên, Loại hàng, Giá, Trang...)</param>
        public async Task<IActionResult> Index(ProductSearchInput input)
        {
            // Thiết lập các giá trị mặc định nếu đầu vào không hợp lệ
            if (input.PageSize <= 0)
                input.PageSize = 12;

            input.OnlySelling = true; // Chỉ hiển thị các mặt hàng đang được rao bán

            if (input.CategoryID < 0) input.CategoryID = 0;
            if (input.MinPrice < 0) input.MinPrice = 0;
            if (input.MaxPrice < 0) input.MaxPrice = 0;

            // Truyền lại giá trị tìm kiếm để hiển thị lên thanh Search trên giao diện
            ViewBag.SearchValue = input.SearchValue;

            // Lấy toàn bộ danh sách loại hàng để hiển thị menu lọc (Sidebar)
            var categories = await CatalogDataService.ListCategoriesAsync(new PaginationSearchInput
            {
                Page = 1,
                PageSize = 10_000, // Lấy tất cả để làm menu
                SearchValue = ""
            });

            // Thực hiện tìm kiếm sản phẩm theo điều kiện
            var result = await CatalogDataService.ListProductsAsync(input);

            // Truyền dữ liệu bổ trợ sang View
            ViewBag.Categories = categories.DataItems ?? new List<Category>();
            ViewBag.Search = input; // Dùng để duy trì trạng thái các ô lọc (Filter state)

            return View(result);
        }

        /// <summary>
        /// Hiển thị thông tin chi tiết của một sản phẩm
        /// </summary>
        /// <param name="id">Mã sản phẩm</param>
        public async Task<IActionResult> Details(int id)
        {
            // 1. Lấy thông tin cơ bản của sản phẩm
            var p = await CatalogDataService.GetProductAsync(id);

            // Nếu không tìm thấy hoặc sản phẩm đã ngừng bán thì báo lỗi 404
            if (p == null || !p.IsSelling)
                return NotFound();

            // 2. Lấy dữ liệu bổ sung: Thuộc tính (màu sắc, kích thước...) và Thư viện ảnh
            ViewBag.Attributes = await CatalogDataService.ListAttributesAsync(id);
            ViewBag.Photos = await CatalogDataService.ListPhotosAsync(id);

            // 3. Lấy danh sách sản phẩm liên quan (cùng loại hàng)
            var related = await CatalogDataService.ListProductsAsync(new ProductSearchInput
            {
                Page = 1,
                PageSize = 8,
                CategoryID = p.CategoryID ?? 0,
                SearchValue = "",
                OnlySelling = true
            });

            // Loại bỏ chính sản phẩm đang xem khỏi danh sách liên quan và lấy tối đa 6 mục
            ViewBag.RelatedProducts = (related.DataItems ?? new List<Product>())
                .Where(x => x.ProductID != p.ProductID)
                .Take(6)
                .ToList();

            return View(p);
        }
    }
}