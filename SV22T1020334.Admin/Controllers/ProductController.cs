using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SV22T1020334.BusinessLayers;
using SV22T1020334.Models.Catalog;
using SV22T1020334.Admin;
using System.Globalization;

namespace SV22T1020334.Admin.Controllers
{
    /// <summary>
    /// Controller quản lý các nghiệp vụ liên quan đến Mặt hàng (Sản phẩm), 
    /// bao gồm thông tin chính, thuộc tính và hình ảnh đi kèm.
    /// </summary>
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.DataManager}")]
    public class ProductController : Controller
    {
        private const int PAGESIZE = 10;
        private const string PRODUCT_SEARCH_INPUT = "ProductSearchInput";

        /// <summary>
        /// Giao diện tra cứu danh sách mặt hàng
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(PRODUCT_SEARCH_INPUT);
            if (input == null)
                input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = PAGESIZE,
                    SearchValue = "",
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = 0,
                    MaxPrice = 0
                };

            return View(input);
        }

        /// <summary>
        /// Tìm kiếm mặt hàng theo các tiêu chí (Loại hàng, NCC, Giá, Từ khóa)
        /// </summary>
        public async Task<IActionResult> Search(ProductSearchInput input)
        {
            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(PRODUCT_SEARCH_INPUT, input);
            return View(result);
        }

        /// <summary>
        /// Hiển thị thông tin chi tiết đầy đủ của một mặt hàng
        /// </summary>
        public async Task<IActionResult> Detail(int id)
        {
            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.ProductID = id;
            ViewBag.Attributes = await CatalogDataService.ListAttributesAsync(id);
            ViewBag.Photos = await CatalogDataService.ListPhotosAsync(id);
            return View(model);
        }

        /// <summary>
        /// Giao diện bổ sung mặt hàng mới
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung mặt hàng";
            var model = new Product()
            {
                ProductID = 0,
                IsSelling = true,
                Price = 0
            };
            ViewBag.ProductID = 0;
            ViewBag.ProductAttributes = new List<ProductAttribute>();
            ViewBag.ProductPhotos = new List<ProductPhoto>();
            return View("Edit", model);
        }

        /// <summary>
        /// Giao diện cập nhật thông tin mặt hàng
        /// </summary>
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin mặt hàng";
            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.ProductID = id;
            ViewBag.ProductAttributes = await CatalogDataService.ListAttributesAsync(id);
            ViewBag.ProductPhotos = await CatalogDataService.ListPhotosAsync(id);
            return View(model);
        }

        /// <summary>
        /// Lưu dữ liệu mặt hàng (Thêm mới hoặc Cập nhật)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SaveData(Product data, IFormFile? uploadPhoto)
        {
            ViewBag.Title = data.ProductID == 0 ? "Bổ sung mặt hàng" : "Cập nhật thông tin mặt hàng";
            try
            {
                string? oldPhotoToDelete = null;
                if (data.ProductID > 0)
                {
                    var oldData = await CatalogDataService.GetProductAsync(data.ProductID);
                    oldPhotoToDelete = oldData?.Photo;
                }

                // Xử lý Parse giá tiền thủ công để tránh lỗi định dạng phân cách
                ModelState.Remove(nameof(data.Price));
                var priceRaw = Request.Form["Price"].FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(priceRaw))
                {
                    if (!TryParseMoneyInput(priceRaw, out var priceParsed))
                        ModelState.AddModelError(nameof(data.Price), "Giá bán không hợp lệ");
                    else
                        data.Price = priceParsed;
                }

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(data.ProductName))
                    ModelState.AddModelError(nameof(data.ProductName), "Vui lòng nhập tên mặt hàng");
                if (data.CategoryID is null or <= 0)
                    ModelState.AddModelError(nameof(data.CategoryID), "Vui lòng chọn loại hàng");
                if (data.SupplierID is null or <= 0)
                    ModelState.AddModelError(nameof(data.SupplierID), "Vui lòng chọn nhà cung cấp");
                if (string.IsNullOrWhiteSpace(data.Unit))
                    ModelState.AddModelError(nameof(data.Unit), "Vui lòng nhập đơn vị tính");

                data.ProductDescription ??= "";

                // Xử lý upload ảnh chính
                if (uploadPhoto != null && uploadPhoto.Length > 0)
                {
                    var uploadedFileName = await SaveProductImageAsync(uploadPhoto);
                    if (uploadedFileName == null)
                        ModelState.AddModelError(nameof(data.Photo), "File ảnh không hợp lệ.");
                    else
                        data.Photo = uploadedFileName;
                }

                if (data.ProductID > 0 && string.IsNullOrWhiteSpace(data.Photo))
                {
                    var oldData = await CatalogDataService.GetProductAsync(data.ProductID);
                    data.Photo = oldData?.Photo;
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.ProductID = data.ProductID;
                    ViewBag.ProductAttributes = data.ProductID > 0 ? await CatalogDataService.ListAttributesAsync(data.ProductID) : new List<ProductAttribute>();
                    ViewBag.ProductPhotos = data.ProductID > 0 ? await CatalogDataService.ListPhotosAsync(data.ProductID) : new List<ProductPhoto>();
                    return View("Edit", data);
                }

                if (data.ProductID == 0)
                    await CatalogDataService.AddProductAsync(data);
                else
                    await CatalogDataService.UpdateProductAsync(data);

                // Dọn dẹp ảnh cũ nếu đã thay ảnh mới
                if (!string.IsNullOrWhiteSpace(oldPhotoToDelete) && !string.Equals(oldPhotoToDelete, data.Photo, StringComparison.OrdinalIgnoreCase))
                {
                    await TryDeleteImageIfUnusedAsync(oldPhotoToDelete);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("Error", "Hệ thống đang bận, Vui lòng thử lại sau!");
                return View("Edit", data);
            }
        }

        /// <summary>
        /// Xác nhận hoặc thực hiện xóa mặt hàng
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            if (Request.Method == "POST")
            {
                if (!await CatalogDataService.DeleteProductAsync(id))
                    TempData["DeleteError"] = "Không xóa được mặt hàng (đang có trong đơn hàng hoặc dữ liệu liên quan).";
                return RedirectToAction("Index");
            }

            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null) return RedirectToAction("Index");

            ViewBag.AllowDelete = !(await CatalogDataService.IsUsedProductAsync(id));
            return View(model);
        }

        #region Thuộc tính mặt hàng (Product Attributes)

        /// <summary>
        /// Danh sách thuộc tính của mặt hàng (Partial View)
        /// </summary>
        public async Task<IActionResult> ListAttributes(int id)
        {
            var data = await CatalogDataService.ListAttributesAsync(id);
            ViewBag.ProductID = id;
            return View(data);
        }

        /// <summary>
        /// Giao diện thêm mới thuộc tính
        /// </summary>
        public IActionResult CreateAttribute(int id)
        {
            if (id <= 0) return RedirectToAction("Create");
            var model = new ProductAttribute() { ProductID = id, DisplayOrder = 1 };
            return View("EditAttribute", model);
        }

        /// <summary>
        /// Giao diện sửa thuộc tính
        /// </summary>
        public async Task<IActionResult> EditAttribute(int id, long attributeId)
        {
            var model = await CatalogDataService.GetAttributeAsync(attributeId);
            if (model == null || model.ProductID != id) return RedirectToAction("Edit", new { id });
            return View("EditAttribute", model);
        }

        /// <summary>
        /// Lưu thuộc tính mặt hàng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SaveAttribute(ProductAttribute data)
        {
            if (string.IsNullOrWhiteSpace(data.AttributeName)) ModelState.AddModelError(nameof(data.AttributeName), "Nhập tên thuộc tính");
            if (string.IsNullOrWhiteSpace(data.AttributeValue)) ModelState.AddModelError(nameof(data.AttributeValue), "Nhập giá trị");
            if (!ModelState.IsValid) return View("EditAttribute", data);

            if (data.AttributeID == 0) await CatalogDataService.AddAttributeAsync(data);
            else await CatalogDataService.UpdateAttributeAsync(data);

            return RedirectToAction("Edit", new { id = data.ProductID });
        }

        /// <summary>
        /// Xóa thuộc tính mặt hàng
        /// </summary>
        public async Task<IActionResult> DeleteAttribute(int id, long attributeId)
        {
            if (Request.Method == "POST")
            {
                await CatalogDataService.DeleteAttributeAsync(attributeId);
                return RedirectToAction("Edit", new { id });
            }
            var model = await CatalogDataService.GetAttributeAsync(attributeId);
            return View("DeleteListAttributes", model);
        }

        #endregion

        #region Ảnh mặt hàng (Product Photos)

        /// <summary>
        /// Danh sách ảnh phụ của mặt hàng
        /// </summary>
        public async Task<IActionResult> ListPhotos(int id)
        {
            var data = await CatalogDataService.ListPhotosAsync(id);
            ViewBag.ProductID = id;
            return View(data);
        }

        /// <summary>
        /// Giao diện thêm ảnh phụ
        /// </summary>
        public IActionResult CreatePhoto(int id)
        {
            if (id <= 0) return RedirectToAction("Create");
            var model = new ProductPhoto() { ProductID = id, DisplayOrder = 1, Description = "" };
            return View("EditPhoto", model);
        }

        /// <summary>
        /// Giao diện cập nhật ảnh phụ
        /// </summary>
        public async Task<IActionResult> EditPhoto(int id, int photoId)
        {
            var model = await CatalogDataService.GetPhotoAsync(photoId);
            if (model == null || model.ProductID != id) return RedirectToAction("Edit", new { id });
            return View("EditPhoto", model);
        }

        /// <summary>
        /// Lưu thông tin ảnh phụ và file ảnh
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SavePhoto(ProductPhoto data, IFormFile? uploadPhoto)
        {
            data.Description ??= "";
            string? oldPhotoToDelete = (data.PhotoID > 0) ? (await CatalogDataService.GetPhotoAsync(data.PhotoID))?.Photo : null;

            if (uploadPhoto != null && uploadPhoto.Length > 0)
            {
                var fileName = await SaveProductImageAsync(uploadPhoto);
                if (fileName != null) data.Photo = fileName;
            }

            if (string.IsNullOrWhiteSpace(data.Photo)) ModelState.AddModelError(nameof(data.Photo), "Vui lòng chọn ảnh");
            if (!ModelState.IsValid) return View("EditPhoto", data);

            if (data.PhotoID == 0) await CatalogDataService.AddPhotoAsync(data);
            else await CatalogDataService.UpdatePhotoAsync(data);

            if (oldPhotoToDelete != null && !string.Equals(oldPhotoToDelete, data.Photo, StringComparison.OrdinalIgnoreCase))
                await TryDeleteImageIfUnusedAsync(oldPhotoToDelete);

            return RedirectToAction("Edit", new { id = data.ProductID });
        }

        /// <summary>
        /// Xóa ảnh phụ của mặt hàng
        /// </summary>
        public async Task<IActionResult> DeletePhoto(int id, int photoId)
        {
            if (Request.Method == "POST")
            {
                var oldPhoto = await CatalogDataService.GetPhotoAsync(photoId);
                await CatalogDataService.DeletePhotoAsync(photoId);
                if (oldPhoto != null) await TryDeleteImageIfUnusedAsync(oldPhoto.Photo);
                return RedirectToAction("Edit", new { id });
            }
            var model = await CatalogDataService.GetPhotoAsync(photoId);
            return View(model);
        }

        #endregion

        #region Helpers (Xử lý tiền tệ, Hình ảnh)

        /// <summary>
        /// Parse chuỗi tiền tệ từ AutoNumeric/Input text sang Decimal
        /// </summary>
        private static bool TryParseMoneyInput(string? raw, out decimal price)
        {
            price = 0m;
            if (string.IsNullOrWhiteSpace(raw)) return true;
            var s = raw.Trim().Replace(" ", "");
            if (s.Contains('.') && s.Contains(',')) s = s.Replace(".", "").Replace(",", ".");
            else if (s.Contains('.') && !s.Contains(',')) s = s.Replace(".", "");
            else if (s.Contains(',') && !s.Contains('.')) s = s.Replace(",", ".");
            return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out price);
        }

        /// <summary>
        /// Lưu file ảnh vào WWWRoot của Admin và đồng bộ sang dự án Shop
        /// </summary>
        private async Task<string?> SaveProductImageAsync(IFormFile file)
        {
            if (file == null || file.Length <= 0) return null;
            var ext = Path.GetExtension(file.FileName)?.ToLower();
            if (string.IsNullOrEmpty(ext) || !AllowedImageExtensions.Contains(ext)) return null;

            var fileName = $"{Guid.NewGuid():N}{ext}";
            var adminPath = Path.Combine(ApplicationContext.WWWRootPath, "images", "products", fileName);

            Directory.CreateDirectory(Path.GetDirectoryName(adminPath)!);
            using (var stream = new FileStream(adminPath, FileMode.Create)) await file.CopyToAsync(stream);

            // Đồng bộ sang project Shop
            try
            {
                var solutionRoot = Directory.GetParent(ApplicationContext.ApplicationRootPath)?.FullName;
                if (solutionRoot != null)
                {
                    var shopPath = Path.Combine(solutionRoot, "SV22T1020250.Shop", "wwwroot", "images", "products", fileName);
                    if (Directory.Exists(Path.GetDirectoryName(shopPath))) System.IO.File.Copy(adminPath, shopPath);
                }
            }
            catch { /* Suppress sync error */ }

            return fileName;
        }

        /// <summary>
        /// Kiểm tra và xóa file vật lý nếu không còn bản ghi nào trong DB sử dụng ảnh đó
        /// </summary>
        private async Task TryDeleteImageIfUnusedAsync(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || fileName == "nophoto.png") return;

            const string sql = @"SELECT (SELECT COUNT(*) FROM Products WHERE Photo = @name) + (SELECT COUNT(*) FROM ProductPhotos WHERE Photo = @name)";
            using var con = new SqlConnection(Configuration.ConnectionString);
            if (await con.ExecuteScalarAsync<int>(sql, new { name = fileName }) == 0)
            {
                DeleteImageInBothSites(fileName);
            }
        }

        /// <summary>
        /// Xóa file vật lý ở cả hai thư mục Admin và Shop
        /// </summary>
        private static void DeleteImageInBothSites(string fileName)
        {
            var adminPath = Path.Combine(ApplicationContext.WWWRootPath, "images", "products", fileName);
            if (System.IO.File.Exists(adminPath)) System.IO.File.Delete(adminPath);

            var solutionRoot = Directory.GetParent(ApplicationContext.ApplicationRootPath)?.FullName;
            if (solutionRoot != null)
            {
                var shopPath = Path.Combine(solutionRoot, "SV22T1020250.Shop", "wwwroot", "images", "products", fileName);
                if (System.IO.File.Exists(shopPath)) System.IO.File.Delete(shopPath);
            }
        }

        private static readonly HashSet<string> AllowedImageExtensions = new() { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        #endregion
    }
}