
using SV22T1020334.Models.Common;
using SV22T1020334.Models.Sales;

namespace SV22T1020334.Models.Sales
{
    /// <summary>
    /// Đầu vào tìm kiếm, phân trang đơn hàng
    /// </summary>
    public class OrderSearchInput : PaginationSearchInput
    {
        /// <summary>
        /// Trạng thái đơn hàng
        /// </summary>
        public OrderStatusEnum Status { get; set; }
        /// <summary>
        /// Từ ngày (ngày lập đơn hàng)
        /// </summary>
        public DateTime? DateFrom { get; set; }
        /// <summary>
        /// Đến ngày (ngày lập đơn hàng)
        /// </summary>
        public DateTime? DateTo { get; set; }

        /// <summary>
        /// Lọc theo khách hàng (0 = không lọc — dùng cho quản trị).
        /// </summary>
        public int CustomerID { get; set; }
    }
}