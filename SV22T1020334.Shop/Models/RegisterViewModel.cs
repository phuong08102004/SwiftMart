namespace SV22T1020334.Shop.Models
{
    /// <summary>
    /// ViewModel dùng cho chức năng đăng ký tài khoản khách hàng mới
    /// </summary>
    public class RegisterViewModel
    {
        /// <summary>
        /// Email đăng ký
        /// </summary>
        public string Email { get; set; } = "";

        /// <summary>
        /// Mật khẩu đăng ký
        /// </summary>
        public string Password { get; set; } = "";

        /// <summary>
        /// Xác nhận lại mật khẩu
        /// </summary>
        public string ConfirmPassword { get; set; } = "";
    }
}