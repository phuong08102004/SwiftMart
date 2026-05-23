using SV22T1020334.Models.Partner;
using System.Collections.Generic;

namespace SV22T1020334.Admin.Models
{
    /// <summary>
    /// Model dùng cho Form xác nhận chuyển đơn hàng cho đơn vị giao hàng (Shipper)
    /// </summary>
    public class OrderShippingFormModel
    {
        /// <summary>
        /// Mã đơn hàng cần giao
        /// </summary>
        public int OrderID { get; set; }

        /// <summary>
        /// Danh sách các đơn vị vận chuyển để chọn trên Dropdown
        /// </summary>
        public List<Shipper> Shippers { get; set; } = new();
    }
}