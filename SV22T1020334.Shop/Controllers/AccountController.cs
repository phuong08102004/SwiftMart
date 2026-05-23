using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020334.BusinessLayers;
using SV22T1020334.Models.Partner;
using SV22T1020334.Shop;
using SV22T1020334.Shop.Models;

namespace SV22T1020334.Shop.Controllers
{
    /// <summary>
    /// Controller xử lý các nghiệp vụ liên quan đến Tài khoản dành riêng cho Khách hàng (Cửa hàng):
    /// Đăng ký, Đăng nhập, Đăng xuất, Cập nhật Hồ sơ và Đổi mật khẩu.
    /// </summary>
    public class AccountController : Controller
    {
        /// <summary>
        /// Hiển thị giao diện Đăng ký tài khoản khách hàng mới.
        /// </summary>
        /// <returns>Trang đăng ký</returns>
        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        /// <summary>
        /// Xử lý dữ liệu Đăng ký được gửi từ form. 
        /// Nếu thành công, tự động chuyển về trang Đăng nhập kèm thông báo.
        /// </summary>
        /// <param name="model">Dữ liệu đăng ký (Email, Mật khẩu)</param>
        /// <returns>Chuyển hướng hoặc trả về View kèm lỗi</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var (ok, _, err) = await SecurityDataService.RegisterCustomerWithAccountAsync(model.Email, model.Password);
            if (!ok)
            {
                ModelState.AddModelError(string.Empty, err ?? "Đăng ký không thành công.");
                return View(model);
            }

            TempData["Message"] = "Đăng ký thành công. Đăng nhập rồi vào Hồ sơ để bổ sung họ tên, điện thoại và địa chỉ trước khi đặt hàng.";
            return RedirectToAction(nameof(Login));
        }

        /// <summary>
        /// Hiển thị giao diện Đăng nhập cho khách hàng.
        /// Hỗ trợ lưu lại đường dẫn (returnUrl) để quay lại trang đang xem dở sau khi đăng nhập.
        /// </summary>
        /// <param name="returnUrl">Đường dẫn trang trước đó (nếu có)</param>
        /// <returns>Trang đăng nhập</returns>
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        /// <summary>
        /// Xử lý nghiệp vụ Đăng nhập: Kiểm tra tài khoản, mã hóa mật khẩu, 
        /// tạo chứng nhận đăng nhập (Cookie) với quyền (Role) là Customer.
        /// </summary>
        /// <param name="model">Thông tin đăng nhập</param>
        /// <param name="returnUrl">Đường dẫn cần quay lại sau khi đăng nhập thành công</param>
        /// <returns>Chuyển hướng về ReturnUrl, hoặc trang chủ</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
                return View(model);

            var hash = HashHelper.HashMD5(model.Password);
            var account = await SecurityDataService.CustomerAuthorizeAsync(model.Email, hash);
            if (account == null)
            {
                ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
                return View(model);
            }

            var user = new ShopUserData
            {
                UserId = account.UserId,
                UserName = account.UserName,
                DisplayName = account.DisplayName,
                Email = account.Email,
                Photo = account.Photo ?? "",
                Roles = new List<string> { ShopRoles.Customer }
            };

            var props = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                AllowRefresh = true
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                user.CreatePrincipal(),
                props);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Xóa phiên đăng nhập (Cookie) của khách hàng.
        /// Yêu cầu phải đang đăng nhập bằng quyền Customer mới được gọi hàm này.
        /// </summary>
        /// <returns>Chuyển hướng về Trang chủ</returns>
        [Authorize(Roles = ShopRoles.Customer)]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Hiển thị thông tin Hồ sơ cá nhân của khách hàng.
        /// Kiểm tra xem khách hàng đã cập nhật đủ thông tin để mua hàng hay chưa (ProfileIncomplete).
        /// </summary>
        /// <param name="returnUrl">Đường dẫn quay lại</param>
        /// <returns>Trang cấu hình hồ sơ</returns>
        [Authorize(Roles = ShopRoles.Customer)]
        [HttpGet]
        public async Task<IActionResult> Profile(string? returnUrl = null)
        {
            var id = User.GetCustomerId();
            if (id == null)
                return RedirectToAction(nameof(Login));
            var c = await PartnerDataService.GetCustomerAsync(id.Value);
            if (c == null)
                return RedirectToAction(nameof(Logout));
            ViewBag.ProfileIncomplete = !CustomerProfileHelper.IsCompleteForCheckout(c);
            c.CustomerName = CustomerProfileHelper.ForEditableDisplay(c.CustomerName);
            c.ContactName = CustomerProfileHelper.ForEditableDisplay(c.ContactName);
            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
            ViewBag.ReturnUrl = returnUrl;
            return View(c);
        }

        /// <summary>
        /// Xử lý việc Cập nhật Hồ sơ cá nhân của khách hàng xuống Database.
        /// Sau khi cập nhật thành công, tự động làm mới lại Cookie (để hiển thị tên mới nếu có đổi tên).
        /// </summary>
        /// <param name="model">Thông tin khách hàng cần cập nhật</param>
        /// <param name="returnUrl">Đường dẫn quay lại</param>
        /// <returns>Chuyển hướng hoặc reload lại form</returns>
        [Authorize(Roles = ShopRoles.Customer)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(Customer model, string? returnUrl = null)
        {
            var id = User.GetCustomerId();
            if (id == null || model.CustomerID != id.Value)
            {
                ModelState.AddModelError(string.Empty, "Phiên không hợp lệ.");
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }

            var existing = await PartnerDataService.GetCustomerAsync(id.Value);
            if (existing == null)
                return RedirectToAction(nameof(Logout));

            model.Email = existing.Email;
            model.CustomerID = id.Value;
            model.IsLocked = existing.IsLocked;

            if (string.IsNullOrWhiteSpace(model.CustomerName))
                ModelState.AddModelError(nameof(model.CustomerName), "Bắt buộc");

            if (!ModelState.IsValid)
            {
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                ViewBag.ReturnUrl = returnUrl;
                ViewBag.ProfileIncomplete = !CustomerProfileHelper.IsCompleteForCheckout(model);
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.ContactName))
                model.ContactName = model.CustomerName;

            if (!await PartnerDataService.UpdateCustomerAsync(model))
            {
                ModelState.AddModelError(string.Empty, "Không lưu được. Kiểm tra dữ liệu.");
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                ViewBag.ReturnUrl = returnUrl;
                ViewBag.ProfileIncomplete = !CustomerProfileHelper.IsCompleteForCheckout(model);
                return View(model);
            }

            var sessionUser = User.GetShopUser();
            if (sessionUser != null)
            {
                sessionUser.DisplayName = model.CustomerName;
                var authResult = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                var props = authResult.Properties ?? new AuthenticationProperties();
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    sessionUser.CreatePrincipal(),
                    props);
            }

            TempData["Message"] = "Đã cập nhật thông tin.";
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction(nameof(Profile));
        }

        /// <summary>
        /// Hiển thị giao diện Đổi mật khẩu cho khách hàng.
        /// </summary>
        /// <returns>Trang đổi mật khẩu</returns>
        [Authorize(Roles = ShopRoles.Customer)]
        [HttpGet]
        public IActionResult ChangePassword() => View(new ChangePasswordShopViewModel());

        /// <summary>
        /// Xử lý Đổi mật khẩu: kiểm tra mật khẩu hiện tại, băm mật khẩu mới và cập nhật Database.
        /// Khi đổi thành công, tự động đăng xuất người dùng ra khỏi hệ thống để bảo mật.
        /// </summary>
        /// <param name="model">Thông tin mật khẩu mới</param>
        /// <returns>Chuyển hướng về trang Đăng nhập hoặc báo lỗi</returns>
        [Authorize(Roles = ShopRoles.Customer)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordShopViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var u = User.GetShopUser();
            if (u?.UserName == null)
                return RedirectToAction(nameof(Login));

            var ok = await SecurityDataService.ChangeCustomerPasswordAsync(
                u.UserName,
                HashHelper.HashMD5(model.OldPassword),
                HashHelper.HashMD5(model.NewPassword));

            if (!ok)
            {
                ModelState.AddModelError(string.Empty, "Mật khẩu hiện tại không đúng.");
                return View(model);
            }

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Message"] = "Đổi mật khẩu thành công. Vui lòng đăng nhập lại.";
            return RedirectToAction(nameof(Login));
        }
    }
}