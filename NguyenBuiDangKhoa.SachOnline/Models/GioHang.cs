using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NguyenBuiDangKhoa.SachOnline.Models
{
    public class GioHang
    {
        [Key]
        public int MaSach { get; set; }

        [StringLength(100)]
        public string? TenSach { get; set; }

        [StringLength(50)]
        public string? AnhBia { get; set; }

        public decimal DonGia { get; set; }

        public int SoLuong { get; set; }

        [NotMapped]
        public decimal ThanhTien
        {
            get { return SoLuong * DonGia; }
        }

        // Constructor mặc định
        public GioHang() { }

        // Constructor với tham số MaSach
        public GioHang(int maSach, SachOnlineContext context)
        {
            var sach = context.Saches.FirstOrDefault(s => s.MaSach == maSach);
            if (sach != null)
            {
                MaSach = maSach;
                TenSach = sach.TenSach;
                AnhBia = sach.AnhBia;
                DonGia = sach.GiaBan ?? 0;
                SoLuong = 1;
            }
        }
    }
}