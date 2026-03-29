using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NguyenBuiDangKhoa.SachOnline.Models
{
    [Table("SACH")]
    public class Sach
    {
        [Key]
        public int MaSach { get; set; }

        [Required]
        public string TenSach { get; set; }

        public string TacGia { get; set; }

        public int? MaChuDe { get; set; }

        public int? MaNXB { get; set; }

        public DateTime? NgayCapNhat { get; set; }

        public int? SoLuongBan { get; set; }

        public decimal? GiaBan { get; set; }

        public string MoTa { get; set; }

        public string AnhBia { get; set; }

        [ForeignKey("MaChuDe")]
        public virtual ChuDe MaChuDeNavigation { get; set; }

        [ForeignKey("MaNXB")]
        public virtual NhaXuatBan MaNXBNavigation { get; set; }

        // ✅ THÊM DÒNG NÀY
        public virtual ICollection<DanhGia> DanhGias { get; set; }
    }
}