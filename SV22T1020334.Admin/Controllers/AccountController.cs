using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020334.Admin;
using SV22T1020334.Admin.Models;
using SV22T1020334.BusinessLayers;

namespace SV22T1020334.Admin.Controllers
{
    /// <summary>
    /// Controller chịu trách nhiệm xử lý các nghiệp vụ liên quan đến tài khoản hệ thống:
    /// Đăng nhập, lưu phiên làm việc (Cookie), Đăng xuất, Đổi mật khẩu và Phân quyền truy cập.
    /// Mặc định yêu cầu người dùng phải đăng nhập mới được truy cập các chức năng trong Controller này.
    /// </summary>
    [Authorize]
    public class AccountController : Controller
    {
        /// <summary>
        /// Hiển thị giao diện Đổi mật khẩu cho người dùng hiện tại
        /// </summary>
        /// <returns>View kèm theo model rỗng để nhập liệu</returns>
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new AccountChangePasswordViewModel());
        }

        /// <summary>
        /// Xử lý nghiệp vụ Đổi mật khẩu: kiểm tra tính hợp lệ, băm mật khẩu mới và lưu xuống cơ sở dữ liệu.
        /// Nếu đổi thành công sẽ tự động đăng xuất và yêu cầu đăng nhập lại.
        /// </summary>
        /// <param name="model">Dữ liệu mật khẩu cũ, mới và xác nhận mật khẩu từ form</param>
        /// <returns>Chuyển hướng về trang Đăng nhập nếu thành công, hoặc trả về View kèm lỗi nếu thất bại</returns>
        [HttpPost]
        public async Task<IActionResult> ChangePassword(AccountChangePasswordViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.OldPassword))
                ModelState.AddModelError(nameof(model.OldPassword), "Vui lòng nhập mật khẩu cũ");
            if (string.IsNullOrWhiteSpace(model.NewPassword))
                ModelState.AddModelError(nameof(model.NewPassword), "Vui lòng nhập mật khẩu mới");
            if (model.NewPassword != model.ConfirmPassword)
                ModelState.AddModelError(nameof(model.ConfirmPassword), "Xác nhận mật khẩu không khớp");

            var userData = User.GetUserData();
            if (userData == null || string.IsNullOrWhiteSpace(userData.UserId) || !int.TryParse(userData.UserId, out int employeeId))
                return RedirectToAction(nameof(Login));

            if (!ModelState.IsValid)
                return View(model);

            var oldHash = CryptHelper.HashMD5(model.OldPassword);
            var newHash = CryptHelper.HashMD5(model.NewPassword);
            bool ok = await HRDataService.ChangeEmployeePasswordAsync(employeeId, oldHash, newHash);
            if (!ok)
            {
                ModelState.AddModelError("Error", "Mật khẩu cũ không đúng hoặc tài khoản không tồn tại");
                return View(model);
            }

            // Đổi mật khẩu thành công -> đăng xuất để đăng nhập lại
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync();
            TempData["Message"] = "Đổi mật khẩu thành công. Vui lòng đăng nhập lại.";
            return RedirectToAction(nameof(Login));
        }

        /// <summary>
        /// Hiển thị giao diện Đăng nhập.
        /// Chức năng này cho phép truy cập tự do (không cần đăng nhập).
        /// </summary>
        /// <returns>Trang đăng nhập</returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Xử lý đăng nhập: Kiểm tra tài khoản, mã hóa mật khẩu, tạo chứng nhận (Principal) 
        /// và lưu trạng thái đăng nhập vào Cookie.
        /// </summary>
        /// <param name="username">Tên đăng nhập</param>
        /// <param name="password">Mật khẩu</param>
        /// <returns>Chuyển hướng về trang chủ nếu thành công, hoặc trả về View kèm thông báo lỗi nếu thất bại</returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string username, string password)
        {
            ViewBag.Username = username;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("Error", "Nhập đủ tên và mật khẩu");
                return View();
            }
            password = CryptHelper.HashMD5(password);

            var userAccount = await SecurityDataService.EmployeeAuthorizeAsync(username, password);
            if (userAccount == null)
            {
                ModelState.AddModelError("Error", "Đăng nhập thất bại");
                return View();
            }

            // Dữ liệu sẽ dùng để "ghi" vào giấy chứng nhận (principal)
            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = (userAccount.RoleNames ?? "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList()
            };

            // Thiết lập phiên đăng nhập (cấp giấy chứng nhận)
            await HttpContext.SignInAsync
                (
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    userData.CreatePrincipal()
                );
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Xử lý Đăng xuất: Xóa toàn bộ Session và xóa Cookie xác thực của người dùng hiện tại.
        /// </summary>
        /// <returns>Chuyển hướng về trang Đăng nhập</returns>
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login");
        }

        /// <summary>
        /// Hiển thị trang báo lỗi khi người dùng cố tình truy cập vào chức năng 
        /// mà tài khoản của họ không được cấp quyền (Roles).
        /// </summary>
        /// <returns>Trang thông báo từ chối quyền truy cập</returns>
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}