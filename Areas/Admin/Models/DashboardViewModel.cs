using System.ComponentModel.DataAnnotations;

namespace Web_BHGD.Areas.Admin.Models
{
    public class DashboardViewModel
    {
        // ================= TỔNG QUAN =================
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int TotalProducts { get; set; }
        public int TotalUsers { get; set; }

        // ================= ĐƠN HÀNG =================
        public int PendingOrders { get; set; }
        public int ConfirmedOrders { get; set; }
        public int ShippingOrders { get; set; }
        public int DeliveredOrders { get; set; }
        public int CancelledOrders { get; set; }

        // ================= SẢN PHẨM =================
        public int LowStockProducts { get; set; }
        public int OutOfStockProducts { get; set; }
        public int TotalProductsInStock { get; set; }
        public int TotalProductsSold { get; set; }

        // ================= THEO THỜI GIAN =================
        public decimal TodayRevenue { get; set; }
        public int TodayOrders { get; set; }
        public decimal ThisWeekRevenue { get; set; }
        public int ThisWeekOrders { get; set; }
        public decimal ThisMonthRevenue { get; set; }
        public int ThisMonthOrders { get; set; }

        // ================= BIỂU ĐỒ =================

        // 👉 FIX LỖI 1: THÊM PROPERTY VIEW ĐANG DÙNG
        public List<RevenueByMonthViewModel> RevenueByMonth { get; set; } = new();

        // (Giữ lại nếu bạn dùng chỗ khác)
        public List<MonthlyRevenueViewModel> MonthlyRevenue { get; set; } = new();
        public List<MonthlyOrderViewModel> MonthlyOrders { get; set; } = new();
        public List<TopSellingProductViewModel> TopSellingProducts { get; set; } = new();
        public List<RecentOrderViewModel> RecentOrders { get; set; } = new();
    }

    // ================= BIỂU ĐỒ DOANH THU =================
    public class RevenueByMonthViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalRevenue { get; set; }

        public string Label => $"{Month:D2}/{Year}";
    }

    public class MonthlyRevenueViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }

        public string MonthName => new DateTime(Year, Month, 1).ToString("MMM yyyy");
        public string MonthShort => new DateTime(Year, Month, 1).ToString("MM/yyyy");
    }

    public class MonthlyOrderViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int TotalOrders { get; set; }
        public int DeliveredOrders { get; set; }
        public int CancelledOrders { get; set; }

        public string MonthName => new DateTime(Year, Month, 1).ToString("MMM yyyy");
        public string MonthShort => new DateTime(Year, Month, 1).ToString("MM/yyyy");
        public decimal SuccessRate => TotalOrders > 0
            ? (decimal)DeliveredOrders / TotalOrders * 100
            : 0;
    }

    public class TopSellingProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int SoldQuantity { get; set; }
        public decimal Price { get; set; }
        public decimal Revenue { get; set; }
        public int Stock { get; set; }

        public string StockStatus =>
            Stock == 0 ? "Hết hàng" :
            Stock <= 10 ? "Sắp hết" : "Còn hàng";

        public string StockStatusClass =>
            Stock == 0 ? "text-danger" :
            Stock <= 10 ? "text-warning" : "text-success";
    }

    public class RecentOrderViewModel
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;

        public string StatusClass => Status switch
        {
            "Chờ xác nhận" => "badge bg-warning",
            "Đã xác nhận" => "badge bg-info",
            "Đang giao hàng" => "badge bg-primary",
            "Đã giao hàng" => "badge bg-success",
            "Huỷ" => "badge bg-danger",
            _ => "badge bg-secondary"
        };

        public string PaymentMethodDisplay => PaymentMethod switch
        {
            "COD" => "Thanh toán khi nhận hàng",
            "BankTransfer" => "Chuyển khoản ngân hàng",
            "CreditCard" => "Thẻ tín dụng",
            _ => PaymentMethod
        };
    }
}
