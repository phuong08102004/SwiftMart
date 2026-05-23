namespace SV22T1020334.Shop.Models
{
    /// <summary>
    /// ViewModel dùng để hiển thị thông tin lỗi hệ thống trên giao diện Shop
    /// </summary>
    public class ErrorViewModel
    {
        /// <summary>
        /// Mã định danh của yêu cầu gây ra lỗi (dùng để tra cứu Log)
        /// </summary>
        public string? RequestId { get; set; }

        /// <summary>
        /// Xác định việc có hiển thị RequestId lên màn hình hay không
        /// </summary>
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}