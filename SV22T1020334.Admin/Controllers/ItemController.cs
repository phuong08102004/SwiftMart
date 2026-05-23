using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SV22T1020334.Admin.Controllers
{
    /// <summary>
    /// Controller trung gian điều hướng các yêu cầu liên quan đến mặt hàng sang ProductController
    /// </summary>
    [Authorize]
    public class ItemController : Controller
    {
        /// <summary>
        /// Điều hướng yêu cầu danh sách mặt hàng sang danh sách sản phẩm
        /// </summary>
        public IActionResult Index() => RedirectToAction("Index", "Product");

        /// <summary>
        /// Điều hướng yêu cầu chỉnh sửa mặt hàng sang chỉnh sửa sản phẩm
        /// </summary>
        /// <param name="id">Mã mặt hàng (sản phẩm)</param>
        public IActionResult Edit(int id) => RedirectToAction("Edit", "Product", new { id });

        /// <summary>
        /// Điều hướng yêu cầu xóa mặt hàng sang xóa sản phẩm
        /// </summary>
        /// <param name="id">Mã mặt hàng (sản phẩm)</param>
        public IActionResult Delete(int id) => RedirectToAction("Delete", "Product", new { id });
    }
}