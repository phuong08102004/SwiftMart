using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020334.Admin.Models;
using SV22T1020334.BusinessLayers;
using System.Diagnostics;

namespace SV22T1020334.Admin.Controllers
{
    /// <summary>
    /// Controller điều hướng trang chủ và các trang hệ thống cơ bản
    /// </summary>
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Giao diện trang Dashboard (thống kê tổng quan)
        /// </summary>
        public async Task<IActionResult> Index()
        {
            ViewBag.Title = "Trang chủ";
            var data = await SalesDataService.GetDashboardDataAsync();
            return View(data);
        }

        /// <summary>
        /// Trang chính sách bảo mật
        /// </summary>
        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Xử lý và hiển thị thông báo lỗi hệ thống
        /// </summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}