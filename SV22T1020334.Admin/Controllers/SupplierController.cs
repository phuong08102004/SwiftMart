using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020334.BusinessLayers;
using SV22T1020334.Models.Common;
using SV22T1020334.Models.Partner;
using SV22T1020334.Admin;

namespace SV22T1020334.Admin.Controllers
{
    /// <summary>
    /// Controller quản lý thông tin các Nhà cung cấp sản phẩm.
    /// </summary>
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.DataManager}")]
    public class SupplierController : Controller
    {
        private const int PAGESIZE = 10;
        private const string SUPPLIER_SEARCH_INPUT = "SupplierSearchInput";

        /// <summary>
        /// Giao diện danh sách nhà cung cấp.
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SUPPLIER_SEARCH_INPUT);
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
        /// Tìm kiếm nhà cung cấp theo phân trang.
        /// </summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            var result = await PartnerDataService.ListSuppliersAsync(input);
            ApplicationContext.SetSessionData(SUPPLIER_SEARCH_INPUT, input);
            return View(result);
        }

        /// <summary>
        /// Giao diện bổ sung nhà cung cấp mới.
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung Nhà cung cấp";
            var model = new Supplier()
            {
                SupplierID = 0
            };
            return View("Edit", model);
        }

        /// <summary>
        /// Giao diện cập nhật thông tin nhà cung cấp.
        /// </summary>
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin Nhà cung cấp";
            var model = await PartnerDataService.GetSupplierAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        /// <summary>
        /// Lưu dữ liệu nhà cung cấp (Thêm mới hoặc Cập nhật).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SaveData(Supplier data)
        {
            ViewBag.Title = data.SupplierID == 0 ? "Bổ sung Nhà cung cấp" : "Cập nhật thông tin Nhà cung cấp";

            try
            {
                // Kiểm tra tính hợp lệ của dữ liệu
                if (string.IsNullOrWhiteSpace(data.SupplierName))
                    ModelState.AddModelError(nameof(data.SupplierName), "Vui lòng nhập tên nhà cung cấp");

                if (string.IsNullOrWhiteSpace(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Vui lòng nhập Email");
                else if (!(await PartnerDataService.ValidateSupplierEmailAsync(data.Email, data.SupplierID)))
                    ModelState.AddModelError(nameof(data.Email), "Email này đã được sử dụng bởi nhà cung cấp khác");

                if (string.IsNullOrWhiteSpace(data.Province))
                    ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn Tỉnh/Thành");

                // Chuẩn hóa dữ liệu tránh giá trị NULL trong CSDL
                data.ContactName ??= "";
                data.Phone ??= "";
                data.Address ??= "";

                if (!ModelState.IsValid)
                {
                    return View("Edit", data);
                }

                // Thực thi lưu dữ liệu
                if (data.SupplierID == 0)
                    await PartnerDataService.AddSupplierAsync(data);
                else
                    await PartnerDataService.UpdateSupplierAsync(data);

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("Error", "Hệ thống đang bận, Vui lòng thử lại sau!");
                return View("Edit", data);
            }
        }

        /// <summary>
        /// Xác nhận xóa hoặc thực hiện xóa nhà cung cấp.
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            if (Request.Method == "POST")
            {
                if (!await PartnerDataService.DeleteSupplierAsync(id))
                    TempData["DeleteError"] = "Không xóa được nhà cung cấp (đang có các mặt hàng liên quan).";
                return RedirectToAction("Index");
            }

            var model = await PartnerDataService.GetSupplierAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.AllowDelete = !(await PartnerDataService.IsUsedSupplierAsync(id));
            return View(model);
        }
    }
}