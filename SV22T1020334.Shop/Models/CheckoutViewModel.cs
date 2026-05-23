namespace SV22T1020334.Shop.Models
{
    /// <summary>
    /// ViewModel dùng để thu nhận thông tin giao hàng khi đặt hàng (Checkout)
    /// </summary>
    public class CheckoutViewModel
    {
        /// <summary>
        /// Tỉnh/Thành giao hàng
        /// </summary>
        public string DeliveryProvince { get; set; } = "";

        /// <summary>
        /// Địa chỉ giao hàng chi tiết
        /// </summary>
        public string DeliveryAddress { get; set; } = "";

        /// <summary>
        /// Số điện thoại người nhận hàng
        /// </summary>
        public string DeliveryPhone { get; set; } = "";
    }
}