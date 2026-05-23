using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020334.Admin;
using SV22T1020334.BusinessLayers;
using SV22T1020334.Models.Catalog;
using SV22T1020334.Models.Common;

namespace SV22T1020334.Admin.Controllers
{
    /// <summary>
    /// Controller quản lý danh mục loại hàng (Admin & DataManager)
    /// </summary>
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.DataManager}")]
    public class CategoryController : Controller
    {
        private readonly IWebHostEnvironment _environment;

        public CategoryController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        private const int PAGESIZE = 10;
        private const string CATEGORY_SEARCH_INPUT = "CategorySearchInput";

        /// <summary>
        /// Giao diện chính danh sách loại hàng, khởi tạo điều kiện tìm kiếm từ Session
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(CATEGORY_SEARCH_INPUT);
            if (input == null)
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = PAGESIZE,
                    SearchValue = ""
                };

            return View(input);
        }

        /// <summary>
        /// Thực hiện tìm kiếm và phân trang loại hàng (Partial View)
        /// </summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            var result = await CatalogDataService.ListCategoriesAsync(input);
            ApplicationContext.SetSessionData(CATEGORY_SEARCH_INPUT, input);
            return View(result);
        }

        /// <summary>
        /// Giao diện thêm mới loại hàng
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung loại hàng";
            var model = new Category()
            {
                CategoryID = 0
            };
            return View("Edit", model);
        }

        /// <summary>
        /// Giao diện cập nhật thông tin loại hàng
        /// </summary>
        /// <param name="id">Mã loại hàng</param>
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin loại hàng";
            var model = await CatalogDataService.GetCategoryAsync(id);
            if (model == null)
                return RedirectToAction("Index");
            return View(model);
        }

        /// <summary>
        /// Lưu dữ liệu loại hàng (Thêm mới hoặc Cập nhật) kèm xử lý ảnh
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SaveData(Category data, IFormFile? photoFile)
        {
            ViewBag.Title = data.CategoryID == 0 ? "Bổ sung loại hàng" : "Cập nhật thông tin loại hàng";
            try
            {
                if (string.IsNullOrWhiteSpace(data.CategoryName))
                    ModelState.AddModelError(nameof(data.CategoryName), "Vui lòng nhập tên loại hàng");

                if (string.IsNullOrEmpty(data.Description))
                    data.Description = "";

                // Xử lý upload ảnh nếu người dùng có chọn file
                if (photoFile != null && photoFile.Length > 0)
                {
                    // Tạo tên file duy nhất dựa trên Ticks để tránh ghi đè
                    string fileName = $"{DateTime.Now.Ticks}_{photoFile.FileName}";
                    string folder = Path.Combine(_environment.WebRootPath, "images", "categories");

                    // Đảm bảo thư mục tồn tại
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string filePath = Path.Combine(folder, fileName);

                    // Ghi file xuống ổ đĩa
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await photoFile.CopyToAsync(stream);
                    }

                    // Xóa ảnh cũ trên server để dọn dẹp bộ nhớ (nếu đang là chế độ Edit và có ảnh cũ)
                    if (!string.IsNullOrWhiteSpace(data.Photo))
                    {
                        string oldFilePath = Path.Combine(folder, data.Photo);
                        if (System.IO.File.Exists(oldFilePath))
                            System.IO.File.Delete(oldFilePath);
                    }

                    data.Photo = fileName;
                }

                if (!ModelState.IsValid)
                    return View("Edit", data);

                if (data.CategoryID == 0)
                    await CatalogDataService.AddCategoryAsync(data);
                else
                    await CatalogDataService.UpdateCategoryAsync(data);

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("Error", "Hệ thống đang bận, Vui lòng thử lại sau!");
                return View("Edit", data);
            }
        }

        /// <summary>
        /// Xóa loại hàng (Chỉ cho phép xóa nếu không có mặt hàng nào thuộc loại này)
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            // Nếu là POST: Thực hiện xóa
            if (Request.Method == "POST")
            {
                if (!await CatalogDataService.DeleteCategoryAsync(id))
                    TempData["DeleteError"] = "Không xóa được loại hàng (đang có mặt hàng thuộc loại này).";
                return RedirectToAction("Index");
            }

            // Nếu là GET: Hiển thị giao diện xác nhận xóa
            var model = await CatalogDataService.GetCategoryAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            // Kiểm tra xem có đang được sử dụng hay không để hiển thị nút Xóa trên View
            ViewBag.AllowDelete = !(await CatalogDataService.IsUsedCategoryAsync(id));
            return View(model);
        }
    }
}