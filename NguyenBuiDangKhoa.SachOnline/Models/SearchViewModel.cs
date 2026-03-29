namespace NguyenBuiDangKhoa.SachOnline.Models
{
    public class SearchViewModel
    {
        public string TuKhoa { get; set; }
        public int? MaChuDe { get; set; }
        public int? MaNXB { get; set; }
        public decimal? GiaMin { get; set; }
        public decimal? GiaMax { get; set; }
        public List<Sach> KetQua { get; set; }
        public List<ChuDe> DanhSachChuDe { get; set; }
        public List<NhaXuatBan> DanhSachNXB { get; set; }
    }
}