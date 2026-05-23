namespace SV22T1020334.Admin.Models
{
    /// <summary>
    /// ViewModel dùng để hiển thị thông tin lỗi hệ thống
    /// </summary>
    public class ErrorViewModel
    {
        /// <summary>
        /// Mã định danh của yêu cầu gây ra lỗi
        /// </summary>
        public string? RequestId { get; set; }

        /// <summary>
        /// Kiểm tra có hiển thị mã yêu cầu hay không
        /// </summary>
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}