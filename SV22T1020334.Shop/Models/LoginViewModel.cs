namespace SV22T1020334.Shop.Models
{
    /// <summary>
    /// ViewModel dùng cho chức năng đăng nhập của khách hàng
    /// </summary>
    public class LoginViewModel
    {
        /// <summary>
        /// Email đăng nhập
        /// </summary>
        public string Email { get; set; } = "";

        /// <summary>
        /// Mật khẩu
        /// </summary>
        public string Password { get; set; } = "";

        /// <summary>
        /// Tùy chọn duy trì đăng nhập
        /// </summary>
        public bool RememberMe { get; set; }
    }
}