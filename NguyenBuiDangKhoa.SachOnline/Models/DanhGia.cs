using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NguyenBuiDangKhoa.SachOnline.Models
{
    [Table("DANHGIA")]
    public class DanhGia
    {
        [Key]
        public int MaDanhGia { get; set; }

        public int MaSach { get; set; }

        public int MaKH { get; set; }

        [Range(1, 5)]
        public int SoSao { get; set; }

        [StringLength(500)]
        public string? BinhLuan { get; set; }  // ✅ Thêm dấu ? cho nullable

        public DateTime NgayDanhGia { get; set; }

        [ForeignKey("MaSach")]
        public virtual Sach? Sach { get; set; }  // ✅ Thêm dấu ?

        [ForeignKey("MaKH")]
        public virtual KhachHang? KhachHang { get; set; }  // ✅ Thêm dấu ?
    }
}