using Microsoft.AspNetCore.Mvc;
using SV22T1020334.BusinessLayers;
using SV22T1020334.Models.Sales;
using SV22T1020334.Shop;

namespace SV22T1020334.Shop.Controllers
{
    /// <summary>
    /// Controller quản lý giỏ hàng của khách hàng (Shop)
    /// </summary>
    public class CartController : Controller
    {
        /// <summary>
        /// Hiển thị trang danh sách các mặt hàng đã thêm vào giỏ
        /// </summary>
        public IActionResult Index()
        {
            return View(ShopCartHelper.GetCart());
        }

        /// <summary>
        /// Thêm mặt hàng vào giỏ hàng hoặc xử lý mua ngay
        /// </summary>
        /// <param name="productId">Mã mặt hàng</param>
        /// <param name="quantity">Số lượng</param>
        /// <param name="buyNow">True nếu là mua ngay (chuyển thẳng đến thanh toán)</param>
        /// <param name="returnUrl">Đường dẫn quay lại sau khi thêm</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity = 1, bool buyNow = false, string? returnUrl = null)
        {
            if (productId <= 0 || quantity <= 0)
            {
                TempData["Error"] = "Sản phẩm hoặc số lượng không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            var p = await CatalogDataService.GetProductAsync(productId);
            if (p == null || !p.IsSelling)
            {
                TempData["Error"] = "Mặt hàng không còn bán.";
                return RedirectToAction("Index", "Products");
            }

            if (buyNow)
            {
                // Mua ngay: Sử dụng một giỏ hàng riêng biệt (Single item) không phụ thuộc giỏ hàng chính
                ShopCartHelper.SetBuyNowCart(new OrderDetailViewInfo
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    Unit = p.Unit,
                    Photo = p.Photo ?? "",
                    Quantity = quantity,
                    SalePrice = p.Price
                });
                return RedirectToAction("Index", "Checkout", new { source = "buyNow" });
            }

            ShopCartHelper.Add(new OrderDetailViewInfo
            {
                ProductID = p.ProductID,
                ProductName = p.ProductName,
                Unit = p.Unit,
                Photo = p.Photo ?? "",
                Quantity = quantity,
                SalePrice = p.Price
            });

            TempData["Message"] = $"Đã thêm «{p.ProductName}» vào giỏ.";
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Details", "Products", new { id = productId });
        }

        /// <summary>
        /// Cập nhật số lượng của một mặt hàng trong giỏ
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int productId, int quantity)
        {
            var p = await CatalogDataService.GetProductAsync(productId);
            if (p == null || !p.IsSelling || quantity <= 0)
            {
                TempData["Error"] = "Cập nhật không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            ShopCartHelper.Update(productId, quantity, p.Price);
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Xóa một mặt hàng ra khỏi giỏ hàng
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            ShopCartHelper.Remove(productId);
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Xóa toàn bộ giỏ hàng
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            ShopCartHelper.Clear();
            return RedirectToAction(nameof(Index));
        }
    }
}