namespace SV22T1020334.Admin.Models
{
    /// <summary>
    /// ViewModel cho chức năng đổi mật khẩu tài khoản cá nhân
    /// </summary>
    public class AccountChangePasswordViewModel
    {
        /// <summary>
        /// Mật khẩu cũ
        /// </summary>
        public string OldPassword { get; set; } = string.Empty;

        /// <summary>
        /// Mật khẩu mới
        /// </summary>
        public string NewPassword { get; set; } = string.Empty;

        /// <summary>
        /// Xác nhận mật khẩu mới
        /// </summary>
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}