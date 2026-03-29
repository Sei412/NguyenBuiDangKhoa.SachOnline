using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NguyenBuiDangKhoa.SachOnline.Models
{
    [Table("DONDATHANG")]
    public class DonDatHang
    {
        [Key]
        public int MaDon { get; set; }

        public int MaKH { get; set; }

        public DateTime NgayDat { get; set; }

        public DateTime? NgayGiao { get; set; }

        public int TinhTrang { get; set; } // 0: Chưa xử lý, 1: Đã xử lý

        public decimal TongTien { get; set; }

        [ForeignKey("MaKH")]
        public virtual KhachHang KhachHang { get; set; }

        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
    }
}