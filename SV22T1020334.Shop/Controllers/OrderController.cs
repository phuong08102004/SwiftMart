using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020334.BusinessLayers;
using SV22T1020334.Models.DataDictionary;
using SV22T1020334.Models.Sales;
using SV22T1020334.Shop;
using System.Text.RegularExpressions;

namespace SV22T1020334.Shop.Controllers
{
    /// <summary>
    /// Controller quản lý danh sách và chi tiết đơn hàng dành cho Khách hàng
    /// </summary>
    [Authorize(Roles = ShopRoles.Customer)]
    public class OrdersController : Controller
    {
        // Regex kiểm tra định dạng số điện thoại hợp lệ (8-20 ký tự, cho phép các ký tự đặc biệt phổ biến)
        private static readonly Regex DeliveryPhoneRegex = new(@"^[0-9+\-\s().]{8,20}$", RegexOptions.Compiled);
        private const string DeliveryPhonePrefix = "SĐT nhận hàng:";

        /// <summary>
        /// Hiển thị danh sách lịch sử đơn hàng của khách hàng (có phân trang)
        /// </summary>
        /// <param name="page">Trang hiện tại</param>
        public async Task<IActionResult> Index(int page = 1)
        {
            var customerId = User.GetCustomerId();
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            var input = new OrderSearchInput
            {
                Page = page < 1 ? 1 : page,
                PageSize = 10,
                SearchValue = "",
                Status = 0 // Mặc định lấy tất cả trạng thái
            };

            var result = await SalesDataService.ListCustomerOrdersAsync(customerId.Value, input);
            return View(result);
        }

        /// <summary>
        /// Xem chi tiết một đơn hàng cụ thể
        /// </summary>
        /// <param name="id">Mã đơn hàng</param>
        public async Task<IActionResult> Details(int id)
        {
            var customerId = User.GetCustomerId();
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            var order = await SalesDataService.GetOrderForCustomerAsync(id, customerId.Value);
            if (order == null)
                return NotFound();

            ViewBag.Details = await SalesDataService.ListDetailsAsync(id);
            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync() ?? new List<Province>();

            // Tách chuỗi DeliveryAddress để hiển thị riêng Số điện thoại và Địa chỉ lên Form sửa
            var (phone, address) = SplitDeliveryAddress(order.DeliveryAddress);
            ViewBag.DeliveryPhone = phone;
            ViewBag.DeliveryStreet = address;

            return View(order);
        }

        /// <summary>
        /// Cập nhật thông tin nhận hàng (chỉ áp dụng khi đơn hàng mới tạo hoặc mới xác nhận)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateDelivery(int id, string deliveryProvince, string deliveryAddress, string deliveryPhone)
        {
            var customerId = User.GetCustomerId();
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            var order = await SalesDataService.GetOrderForCustomerAsync(id, customerId.Value);
            if (order == null)
                return NotFound();

            // Kiểm tra trạng thái: Chỉ cho phép sửa khi chưa đi giao hoặc chưa hoàn tất
            if (order.Status != OrderStatusEnum.New && order.Status != OrderStatusEnum.Accepted)
            {
                TempData["Error"] = "Không thể sửa thông tin giao hàng khi đơn đã chuyển sang trạng thái xử lý/vận chuyển.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var p = (deliveryProvince ?? "").Trim();
            var a = (deliveryAddress ?? "").Trim();
            var ph = (deliveryPhone ?? "").Trim();

            if (string.IsNullOrWhiteSpace(p) || string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(ph))
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ Tỉnh/thành, Địa chỉ và Số điện thoại nhận hàng.";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (!DeliveryPhoneRegex.IsMatch(ph))
            {
                TempData["Error"] = "Số điện thoại nhận hàng không đúng định dạng.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Kết hợp lại thành chuỗi chuẩn để lưu vào database (giống format lúc Checkout)
            var combinedAddress = $"{DeliveryPhonePrefix} {ph}\n{a}";

            var updated = new Order
            {
                OrderID = id,
                CustomerID = customerId.Value,
                DeliveryProvince = p,
                DeliveryAddress = combinedAddress
            };

            var ok = await SalesDataService.UpdateOrderAsync(updated);
            TempData[ok ? "Message" : "Error"] = ok ? "Đã cập nhật thông tin giao hàng thành công." : "Cập nhật thất bại (đơn hàng có thể đã thay đổi trạng thái).";

            return RedirectToAction(nameof(Details), new { id });
        }

        /// <summary>
        /// Hủy đơn hàng từ phía khách hàng
        /// </summary>
        /// <param name="id">Mã đơn hàng cần hủy</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var customerId = User.GetCustomerId();
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            var order = await SalesDataService.GetOrderForCustomerAsync(id, customerId.Value);
            if (order == null)
                return NotFound();

            // Khách hàng chỉ được phép tự hủy đơn khi đơn chưa được giao đi
            if (order.Status != OrderStatusEnum.New && order.Status != OrderStatusEnum.Accepted)
            {
                TempData["Error"] = "Không thể hủy đơn hàng ở trạng thái hiện tại (Đơn đã được gửi đi hoặc đã hoàn tất).";
                return RedirectToAction(nameof(Details), new { id });
            }

            var ok = await SalesDataService.CancelOrderAsync(id);
            TempData[ok ? "Message" : "Error"] = ok ? "Đã hủy đơn hàng thành công." : "Không thể hủy đơn hàng vào lúc này.";

            return RedirectToAction(nameof(Details), new { id });
        }

        /// <summary>
        /// Hàm hỗ trợ tách chuỗi địa chỉ gộp (SĐT + Địa chỉ) thành các phần riêng biệt
        /// </summary>
        /// <param name="raw">Chuỗi thô từ database</param>
        /// <returns>Tuple chứa (Số điện thoại, Địa chỉ)</returns>
        private static (string phone, string address) SplitDeliveryAddress(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return ("", "");

            var text = raw.Trim();
            // Cấu trúc mong đợi: "SĐT nhận hàng: {phone}\n{address}"
            if (text.StartsWith(DeliveryPhonePrefix, StringComparison.OrdinalIgnoreCase))
            {
                var rest = text.Substring(DeliveryPhonePrefix.Length).Trim();
                var idx = rest.IndexOf('\n');
                if (idx >= 0)
                {
                    var phone = rest.Substring(0, idx).Trim().TrimStart(':').Trim();
                    var addr = rest.Substring(idx + 1).Trim();
                    return (phone, addr);
                }
                return (rest.Trim().TrimStart(':').Trim(), "");
            }
            return ("", text);
        }
    }
}