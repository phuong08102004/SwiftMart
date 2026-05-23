
using SV22T1020334.Models.Sales;
using SV22T1020334.Shop;

namespace SV22T1020334.Shop
{
    public static class ShopCartHelper
    {
        private const string CartKey = "ShopShoppingCart";
        private const string BuyNowCartKey = "ShopBuyNowCart";

        public static List<OrderDetailViewInfo> GetCart()
        {
            var cart = ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(CartKey);
            if (cart == null)
            {
                cart = new List<OrderDetailViewInfo>();
                ApplicationContext.SetSessionData(CartKey, cart);
            }
            return cart;
        }

        public static List<OrderDetailViewInfo> GetBuyNowCart()
        {
            return ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(BuyNowCartKey) ?? new List<OrderDetailViewInfo>();
        }

        public static bool HasBuyNowCart()
        {
            var cart = ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(BuyNowCartKey);
            return cart != null && cart.Count > 0;
        }

        public static void SetBuyNowCart(OrderDetailViewInfo item)
        {
            ApplicationContext.SetSessionData(BuyNowCartKey, new List<OrderDetailViewInfo> { item });
        }

        public static void ClearBuyNowCart()
        {
            ApplicationContext.SetSessionData(BuyNowCartKey, new List<OrderDetailViewInfo>());
        }

        public static List<OrderDetailViewInfo> GetCartForCheckout()
        {
            return HasBuyNowCart() ? GetBuyNowCart() : GetCart();
        }

        public static void ClearCartForCheckout()
        {
            if (HasBuyNowCart()) ClearBuyNowCart();
            else Clear();
        }

        public static void Add(OrderDetailViewInfo item)
        {
            var cart = GetCart();
            var existing = cart.Find(m => m.ProductID == item.ProductID);
            if (existing == null)
                cart.Add(item);
            else
            {
                existing.Quantity += item.Quantity;
                existing.SalePrice = item.SalePrice;
            }
            ApplicationContext.SetSessionData(CartKey, cart);
        }

        public static void Update(int productId, int quantity, decimal salePrice)
        {
            if (productId <= 0 || quantity <= 0 || salePrice < 0) return;
            var cart = GetCart();
            var item = cart.Find(m => m.ProductID == productId);
            if (item != null)
            {
                item.Quantity = quantity;
                item.SalePrice = salePrice;
                ApplicationContext.SetSessionData(CartKey, cart);
            }
        }

        public static void Remove(int productId)
        {
            var cart = GetCart();
            var i = cart.FindIndex(m => m.ProductID == productId);
            if (i >= 0)
            {
                cart.RemoveAt(i);
                ApplicationContext.SetSessionData(CartKey, cart);
            }
        }

        public static void Clear()
        {
            ApplicationContext.SetSessionData(CartKey, new List<OrderDetailViewInfo>());
        }
    }
}