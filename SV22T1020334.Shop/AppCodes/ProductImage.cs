namespace SV22T1020334.Shop
{
    public static class ProductImage
    {
        /// <summary>Ảnh mặc định (bản sao cục bộ của default-thumbnail-400.jpg).</summary>
        public const string DefaultFileName = "default-thumbnail-400.jpg";

        /// <summary>Tên file ảnh trong wwwroot/images/products (hoặc ảnh mặc định nếu trống).</summary>
        public static string FileName(string? photo) =>
            string.IsNullOrWhiteSpace(photo) ? DefaultFileName : photo.Trim();
    }
}