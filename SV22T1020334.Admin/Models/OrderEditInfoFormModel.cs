using SV22T1020334.Models.DataDictionary;
using System.Collections.Generic;

namespace SV22T1020334.Admin.Models
{
    /// <summary>
    /// Model dùng cho Form chỉnh sửa thông tin giao hàng của đơn hàng
    /// </summary>
    public class OrderEditInfoFormModel
    {
        /// <summary>
        /// Mã đơn hàng
        /// </summary>
        public int OrderID { get; set; }

        /// <summary>
        /// Mã khách hàng
        /// </summary>
        public int? CustomerID { get; set; }

        /// <summary>
        /// Tỉnh/thành giao hàng
        /// </summary>
        public string? DeliveryProvince { get; set; }

        /// <summary>
        /// Địa chỉ chi tiết giao hàng
        /// </summary>
        public string? DeliveryAddress { get; set; }

        /// <summary>
        /// Danh sách các tỉnh/thành để chọn trên Dropdown
        /// </summary>
        public List<Province> Provinces { get; set; } = new();
    }
}