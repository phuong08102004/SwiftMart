using SV22T1020334.Models.HR;

namespace SV22T1020334.Admin.Models
{
    /// <summary>
    /// ViewModel cho chức năng đổi mật khẩu nhân viên
    /// </summary>
    public class EmployeeChangePasswordViewModel
    {
        /// <summary>
        /// Thông tin nhân viên
        /// </summary>
        public Employee Employee { get; set; } = new Employee();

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