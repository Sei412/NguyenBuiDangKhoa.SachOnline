using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NguyenBuiDangKhoa.SachOnline.Models
{
    [Table("BANNER")]
    public class Banner
    {
        [Key]
        public int MaBanner { get; set; }

        [Required(ErrorMessage = "Ảnh banner không được để trống")]
        [StringLength(100)]
        public string HinhAnh { get; set; }

        [StringLength(100)]
        public string TieuDe { get; set; }

        [StringLength(200)]
        public string NoiDung { get; set; }

        [StringLength(200)]
        public string Link { get; set; }

        public int ThuTu { get; set; }

        public bool HienThi { get; set; }
    }
}