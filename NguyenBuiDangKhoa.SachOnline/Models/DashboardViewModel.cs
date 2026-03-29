using System.Collections.Generic;

namespace NguyenBuiDangKhoa.SachOnline.Models
{
    public class DashboardViewModel
    {
        public int TongSach { get; set; }
        public int TongDonHang { get; set; }
        public decimal TongDoanhThu { get; set; }
        public int TongKhachHang { get; set; }
        public int SachMoiThang { get; set; }
        public decimal DoanhThuThangNay { get; set; }
        public int KhachMoiThang { get; set; }
        public int DaGiao { get; set; }
        public List<decimal> DoanhThuTheoNgay { get; set; }
        public List<string> NgayTrongTuan { get; set; }
        public List<TopSachBanChayItem> TopSachBanChay { get; set; }
        public int DonHangChuaXuLy { get; set; }
        public int DonHangDaXuLy { get; set; }
        public int DonHangDaGiao { get; set; }
    }

    public class TopSachBanChayItem
    {
        public string TenSach { get; set; }
        public int SoLuongBan { get; set; }
    }
}