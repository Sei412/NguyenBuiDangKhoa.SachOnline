using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NguyenBuiDangKhoa.SachOnline.Models
{
    [Table("NHAXUATBAN")]
    public class NhaXuatBan
    {
        [Key]
        public int MaNXB { get; set; }

        [Required]
        public string TenNXB { get; set; }

        public string DiaChi { get; set; }

        public string DienThoai { get; set; }

        public virtual ICollection<Sach> Saches { get; set; }
    }
}