using Microsoft.AspNetCore.Mvc;
using SV22T1020334.BusinessLayers;
using SV22T1020334.Models.Catalog;
using SV22T1020334.Models.Common;
using SV22T1020334.Shop.Models;
using System.Diagnostics;

namespace SV22T1020334.Shop.Controllers
{
    /// <summary>
    /// Controller điều hướng trang chủ và các trang thông tin chung của hệ thống Shop
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// Hiển thị trang chủ với danh sách Loại hàng và các Sản phẩm nổi bật
        /// </summary>
        public async Task<IActionResult> Index()
        {
            // 1. Lấy danh sách loại hàng để hiển thị menu hoặc danh mục bên lề (Lấy tối đa 12 loại)
            var categories = await CatalogDataService.ListCategoriesAsync(new PaginationSearchInput
            {
                Page = 1,
                PageSize = 12,
                SearchValue = ""
            });

            // 2. Lấy danh sách sản phẩm mới/nổi bật để hiển thị giữa trang (Chỉ lấy sản phẩm đang bán)
            var input = new ProductSearchInput
            {
                Page = 1,
                PageSize = 8, // Hiển thị 8 sản phẩm tiêu biểu trên trang chủ
                SearchValue = "",
                OnlySelling = true
            };

            var featured = await CatalogDataService.ListProductsAsync(input);

            // Truyền dữ liệu sang View thông qua ViewBag và Model
            ViewBag.Categories = categories.DataItems ?? new List<Category>();

            return View(featured);
        }

        /// <summary>
        /// Trang chính sách bảo mật và điều khoản sử dụng
        /// </summary>
        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Xử lý hiển thị lỗi tập trung cho hệ thống Shop
        /// </summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}