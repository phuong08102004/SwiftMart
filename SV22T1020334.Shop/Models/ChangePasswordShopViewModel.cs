namespace SV22T1020334.Shop.Models
{
    /// <summary>
    /// ViewModel cho chức năng đổi mật khẩu khách hàng tại trang Shop
    /// </summary>
    public class ChangePasswordShopViewModel
    {
        /// <summary>
        /// Mật khẩu cũ
        /// </summary>
        public string OldPassword { get; set; } = "";

        /// <summary>
        /// Mật khẩu mới
        /// </summary>
        public string NewPassword { get; set; } = "";

        /// <summary>
        /// Xác nhận mật khẩu mới
        /// </summary>
        public string ConfirmPassword { get; set; } = "";
    }
}