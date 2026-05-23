using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020334.BusinessLayers;
using SV22T1020334.Models.Common;
using SV22T1020334.Models.Partner;
using SV22T1020334.Admin;

namespace SV22T1020334.Admin.Controllers
{
    /// <summary>
    /// Controller quản lý các nghiệp vụ liên quan đến Người giao hàng (Shipper).
    /// </summary>
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.DataManager}")]
    public class ShipperController : Controller
    {
        private const int PAGESIZE = 10;
        private const string SHIPPER_SEARCH_INPUT = "ShipperSearchInput";

        /// <summary>
        /// Giao diện chính: Hiển thị form tìm kiếm và chuẩn bị dữ liệu phân trang.
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SHIPPER_SEARCH_INPUT);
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
        /// Thực hiện tìm kiếm và trả về danh sách Shipper (thường dùng cho Ajax Load).
        /// </summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            var result = await PartnerDataService.ListShippersAsync(input);
            ApplicationContext.SetSessionData(SHIPPER_SEARCH_INPUT, input);
            return View(result);
        }

        /// <summary>
        /// Giao diện thêm mới người giao hàng.
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung người giao hàng";
            var model = new Shipper()
            {
                ShipperID = 0
            };
            return View("Edit", model);
        }

        /// <summary>
        /// Giao diện cập nhật thông tin người giao hàng.
        /// </summary>
        /// <param name="id">Mã người giao hàng</param>
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin người giao hàng";
            var model = await PartnerDataService.GetShipperAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        /// <summary>
        /// Lưu dữ liệu người giao hàng (Thêm mới hoặc Cập nhật).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SaveData(Shipper data)
        {
            ViewBag.Title = data.ShipperID == 0 ? "Bổ sung người giao hàng" : "Cập nhật thông tin người giao hàng";

            try
            {
                // Kiểm tra tính hợp lệ của dữ liệu
                if (string.IsNullOrWhiteSpace(data.ShipperName))
                    ModelState.AddModelError(nameof(data.ShipperName), "Vui lòng nhập tên người giao hàng");

                if (string.IsNullOrWhiteSpace(data.Phone))
                    ModelState.AddModelError(nameof(data.Phone), "Vui lòng nhập số điện thoại");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                // Xử lý lưu vào CSDL
                if (data.ShipperID == 0)
                    await PartnerDataService.AddShipperAsync(data);
                else
                    await PartnerDataService.UpdateShipperAsync(data);

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("Error", "Hệ thống đang bận, Vui lòng thử lại sau!");
                return View("Edit", data);
            }
        }

        /// <summary>
        /// Xác nhận xóa hoặc thực hiện xóa người giao hàng.
        /// </summary>
        /// <param name="id">Mã người giao hàng cần xóa</param>
        public async Task<IActionResult> Delete(int id)
        {
            // Nếu là POST thì thực hiện xóa
            if (Request.Method == "POST")
            {
                if (!await PartnerDataService.DeleteShipperAsync(id))
                    TempData["DeleteError"] = "Không xóa được người giao hàng (đang được gán cho các đơn hàng).";

                return RedirectToAction("Index");
            }

            // Nếu là GET thì hiển thị giao diện xác nhận xóa
            var model = await PartnerDataService.GetShipperAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.AllowDelete = !(await PartnerDataService.IsUsedShipperAsync(id));
            return View(model);
        }
    }
}