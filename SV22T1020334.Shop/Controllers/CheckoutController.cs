using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020334.BusinessLayers;
using SV22T1020334.Models.Sales;
using SV22T1020334.Shop;
using SV22T1020334.Shop.Models;

namespace SV22T1020334.Shop.Controllers
{
    /// <summary>
    /// Controller xử lý quá trình thanh toán và hoàn tất đơn hàng
    /// </summary>
    [Authorize(Roles = ShopRoles.Customer)]
    public class CheckoutController : Controller
    {
        /// <summary>
        /// Hiển thị trang xác nhận thông tin giao hàng và thanh toán
        /// </summary>
        /// <param name="source">Nguồn đặt hàng (ví dụ: "buyNow" nếu mua trực tiếp từ trang chi tiết)</param>
        [HttpGet]
        public async Task<IActionResult> Index(string? source = null)
        {
            var isBuyNow = string.Equals(source, "buyNow", StringComparison.OrdinalIgnoreCase);
            var cart = isBuyNow ? ShopCartHelper.GetBuyNowCart() : ShopCartHelper.GetCartForCheckout();

            if (cart.Count == 0)
            {
                TempData["Error"] = isBuyNow ? "Không có sản phẩm Mua ngay để thanh toán." : "Giỏ hàng trống.";
                return RedirectToAction("Index", "Cart");
            }

            var customerId = User.GetCustomerId();
            if (customerId == null)
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Checkout") });

            // Kiểm tra hồ sơ khách hàng đã đủ thông tin giao hàng cơ bản chưa
            var customer = await PartnerDataService.GetCustomerAsync(customerId.Value);
            if (customer == null || !CustomerProfileHelper.IsCompleteForCheckout(customer))
            {
                TempData["ProfileRequired"] =
                    "Vui lòng bổ sung họ tên đầy đủ, số điện thoại, tỉnh/thành và địa chỉ trong Hồ sơ trước khi đặt hàng.";
                return RedirectToAction("Profile", "Account", new { returnUrl = Url.Action("Index", "Checkout") });
            }

            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
            ViewBag.CheckoutCart = cart;
            ViewBag.CheckoutSource = isBuyNow ? "buyNow" : "";

            // Tự động điền thông tin giao hàng mặc định từ hồ sơ khách hàng
            var vm = new CheckoutViewModel
            {
                DeliveryProvince = customer.Province?.Trim() ?? "",
                DeliveryAddress = customer.Address?.Trim() ?? "",
                DeliveryPhone = customer.Phone?.Trim() ?? ""
            };
            return View(vm);
        }

        /// <summary>
        /// Xử lý lưu đơn hàng vào hệ thống
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CheckoutViewModel model, string? source = null)
        {
            var isBuyNow = string.Equals(source, "buyNow", StringComparison.OrdinalIgnoreCase);
            var cart = isBuyNow ? ShopCartHelper.GetBuyNowCart() : ShopCartHelper.GetCartForCheckout();

            if (cart.Count == 0)
            {
                TempData["Error"] = isBuyNow ? "Không có sản phẩm Mua ngay để thanh toán." : "Giỏ hàng trống.";
                return RedirectToAction("Index", "Cart");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                ViewBag.CheckoutCart = cart;
                ViewBag.CheckoutSource = isBuyNow ? "buyNow" : "";
                return View(model);
            }

            var customerId = User.GetCustomerId();
            if (customerId == null)
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Checkout") });

            var customer = await PartnerDataService.GetCustomerAsync(customerId.Value);
            if (!CustomerProfileHelper.IsCompleteForCheckout(customer))
            {
                TempData["ProfileRequired"] =
                    "Vui lòng bổ sung đầy đủ thông tin hồ sơ trước khi đặt hàng.";
                return RedirectToAction("Profile", "Account", new { returnUrl = Url.Action("Index", "Checkout") });
            }

            // Chuyển đổi dữ liệu giỏ hàng sang danh sách chi tiết đơn hàng (OrderDetail)
            var lines = cart.Select(x => new OrderDetail
            {
                ProductID = x.ProductID,
                Quantity = x.Quantity,
                SalePrice = x.SalePrice
            }).ToList();

            // Gọi Business Layer để tạo đơn hàng và chi tiết đơn hàng trong cùng một Transaction
            var orderId = await SalesDataService.CreateOrderWithDetailsAsync(
                customerId.Value,
                model.DeliveryProvince.Trim(),
                model.DeliveryAddress.Trim(),
                lines,
                model.DeliveryPhone.Trim());

            if (orderId <= 0)
            {
                ModelState.AddModelError(string.Empty, "Không tạo được đơn hàng. Vui lòng kiểm tra lại trạng thái các sản phẩm.");
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                return View(model);
            }

            // Xóa giỏ hàng sau khi đặt thành công (nếu là mua ngay thì xóa giỏ buyNow, nếu là giỏ chính thì xóa giỏ chính)
            ShopCartHelper.ClearCartForCheckout();

            TempData["Message"] = "Đặt hàng thành công. Cảm ơn bạn đã mua sắm!";
            return RedirectToAction("Details", "Orders", new { id = orderId });
        }
    }
}