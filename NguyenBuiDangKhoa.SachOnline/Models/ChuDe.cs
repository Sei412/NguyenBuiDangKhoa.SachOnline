using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NguyenBuiDangKhoa.SachOnline.Models
{
    [Table("CHUDE")]
    public class ChuDe
    {
        [Key]
        public int MaChuDe { get; set; }
        public string TenChuDe { get; set; }
    }
}