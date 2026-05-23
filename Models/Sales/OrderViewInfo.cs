using SV22T1020334.Models.Sales;

namespace SV22T1020334.Models.Sales
{
    /// <summary>
    /// Lớp chứa thông tin hiển thị đầy đủ của một đơn hàng,
    /// bao gồm thông tin khách hàng, nhân viên, shipper và chi tiết đơn hàng
    /// </summary>
    public class OrderViewInfo
    {
        /// <summary>
        /// Mã đơn hàng
        /// </summary>
        public int OrderID { get; set; }
        /// <summary>
        /// Thời gian đặt hàng
        /// </summary>
        public DateTime OrderTime { get; set; }
        /// <summary>
        /// Thời gian xác nhận đơn hàng
        /// </summary>
        public DateTime? AcceptTime { get; set; }
        /// <summary>
        /// Thời gian giao hàng
        /// </summary>
        public DateTime? ShippedTime { get; set; }
        /// <summary>
        /// Thời gian hoàn thành đơn hàng
        /// </summary>
        public DateTime? FinishedTime { get; set; }
        /// <summary>
        /// Trạng thái đơn hàng
        /// </summary>
        public OrderStatusEnum Status { get; set; }
        /// <summary>
        /// Mô tả trạng thái đơn hàng bằng chuỗi văn bản
        /// </summary>
        public string StatusDescription { get; set; } = "";
        /// <summary>
        /// Mã khách hàng đặt hàng
        /// </summary>
        public int? CustomerID { get; set; }
        /// <summary>
        /// Tên khách hàng đặt hàng
        /// </summary>
        public string CustomerName { get; set; } = "";
        /// <summary>
        /// Địa chỉ của khách hàng
        /// </summary>
        public string CustomerAddress { get; set; } = "";
        /// <summary>
        /// Số điện thoại của khách hàng
        /// </summary>
        public string CustomerPhone { get; set; } = "";
        /// <summary>
        /// Địa chỉ email của khách hàng
        /// </summary>
        public string CustomerEmail { get; set; } = "";

        /// <summary>
        /// Tên người liên hệ nhận hàng
        /// </summary>
        public string CustomerContactName { get; set; } = "";
        /// <summary>
        /// Mã nhân viên xử lý đơn hàng
        /// </summary>

        public int? EmployeeID { get; set; }
        /// <summary>
        /// Tên nhân viên xử lý đơn hàng
        /// </summary>
        public string EmployeeName { get; set; } = "";
        /// <summary>
        /// Mã đơn vị vận chuyển
        /// </summary>
        public int? ShipperID { get; set; }
        /// <summary>
        /// Tên đơn vị vận chuyển (shipper)
        /// </summary>
        public string ShipperName { get; set; } = "";
        /// <summary>
        /// Số điện thoại liên hệ của shipper
        /// </summary>
        public string ShipperPhone { get; set; } = "";
        /// <summary>
        /// Tỉnh/thành phố giao hàng
        /// </summary>
        public string? DeliveryProvince { get; set; }
        /// <summary>
        /// Địa chỉ giao hàng cụ thể
        /// </summary>
        public string? DeliveryAddress { get; set; }
        /// <summary>
        /// Phí vận chuyển (có thể null nếu chưa xác định)
        /// </summary>
        public decimal? ShippingCost { get; set; }
        /// <summary>
        /// Danh sách các sản phẩm trong đơn hàng
        /// </summary>
        public List<OrderDetail> Details { get; set; } = new List<OrderDetail>();
    }
}