using System;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web_BHGD.Areas.Admin.Models;
using Web_BHGD.Models;

namespace Web_BHGD.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel();

            // =====================================================
            // 🔹 TÍNH NGÀY ĐẦU CỦA 6 THÁNG GẦN NHẤT
            // =====================================================
            var firstDayOfSixMonthsAgo = DateTime.Now.AddMonths(-5);
            firstDayOfSixMonthsAgo = new DateTime(
                firstDayOfSixMonthsAgo.Year,
                firstDayOfSixMonthsAgo.Month,
                1
            );

            // =====================================================
            // 🔹 DOANH THU 6 THÁNG (QUAN TRỌNG)
            // =====================================================
            var monthlyRevenue = _context.Orders
                .Where(o =>
                    o.IsPaid == true &&
                    o.Status == "Đã giao hàng" &&
                    o.OrderDate >= firstDayOfSixMonthsAgo
                )
                .GroupBy(o => new
                {
                    o.OrderDate.Year,
                    o.OrderDate.Month
                })
                .Select(g => new MonthlyRevenueViewModel
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Revenue = g.Sum(x => x.TotalPrice),
                    OrderCount = g.Count()
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToList();

            model.MonthlyRevenue = monthlyRevenue;

            // =====================================================
            // 🔹 TỔNG DOANH THU
            // =====================================================
            model.TotalRevenue = _context.Orders
                .Where(o => o.IsPaid == true && o.Status == "Đã giao hàng")
                .Sum(o => (decimal?)o.TotalPrice) ?? 0;

            // =====================================================
            // 🔹 THỐNG KÊ TỔNG
            // =====================================================
            model.TotalOrders = _context.Orders.Count();
            model.TotalProducts = _context.Products.Count();
            model.TotalUsers = _context.Users.Count();

            // =====================================================
            // 🔹 THỐNG KÊ ĐƠN HÀNG THEO TRẠNG THÁI
            // =====================================================
            model.PendingOrders = _context.Orders.Count(o => o.Status == "Chờ xác nhận");
            model.ConfirmedOrders = _context.Orders.Count(o => o.Status == "Đã xác nhận");
            model.ShippingOrders = _context.Orders.Count(o => o.Status == "Đang giao hàng");
            model.DeliveredOrders = _context.Orders.Count(o => o.Status == "Đã giao hàng");
            model.CancelledOrders = _context.Orders.Count(o => o.Status == "Huỷ");

            // =====================================================
            // 🔹 DOANH THU HÔM NAY
            // =====================================================
            var today = DateTime.Today;

            model.TodayRevenue = _context.Orders
                .Where(o =>
                    o.IsPaid == true &&
                    o.Status == "Đã giao hàng" &&
                    o.OrderDate.Date == today
                )
                .Sum(o => (decimal?)o.TotalPrice) ?? 0;

            model.TodayOrders = _context.Orders
                .Count(o => o.OrderDate.Date == today);

            // =====================================================
            // 🔹 DOANH THU THÁNG NÀY
            // =====================================================
            var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1);

            model.ThisMonthRevenue = _context.Orders
                .Where(o =>
                    o.IsPaid == true &&
                    o.Status == "Đã giao hàng" &&
                    o.OrderDate >= startOfMonth &&
                    o.OrderDate < endOfMonth
                )
                .Sum(o => (decimal?)o.TotalPrice) ?? 0;

            model.ThisMonthOrders = _context.Orders
                .Count(o => o.OrderDate >= startOfMonth && o.OrderDate < endOfMonth);

            // =====================================================
            return View(model);
        }
    }
}
