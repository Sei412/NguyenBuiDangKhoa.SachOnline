using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NguyenBuiDangKhoa.SachOnline.Models;
using X.PagedList;
using X.PagedList.Extensions;
using X.PagedList.Mvc.Core;

namespace NguyenBuiDangKhoa.SachOnline.Controllers
{
    public class SachOnlineController : Controller
    {
        private readonly SachOnlineContext _context;

        public SachOnlineController(SachOnlineContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? page)
        {
            int pageSize = 6; // Số sách mỗi trang (bạn đang hiển thị 6 cuốn)
            int pageNumber = page ?? 1; // Trang hiện tại, mặc định là trang 1

            var sach = _context.Saches
                .OrderByDescending(s => s.NgayCapNhat)
                .ToPagedList(pageNumber, pageSize);

            return View(sach);
        }

        public IActionResult ChuDePartial()
        {
            var chuDe = _context.ChuDes.ToList();
            return PartialView("_ChuDePartial", chuDe);
        }

        public IActionResult NhaXuatBanPartial()
        {
            var nxb = _context.NhaXuatBans.ToList();
            return PartialView("_NhaXuatBanPartial", nxb);
        }

        //ACTION
        public IActionResult SachTheoChuDe(int id)
        {
            var sach = _context.Saches
                .Where(s => s.MaChuDe == id)
                .Include(s => s.MaChuDeNavigation)
                .ToList();

            ViewBag.TenChuDe = _context.ChuDes.Find(id)?.TenChuDe;
            return View(sach);
        }

        //ACTION
        public IActionResult SachTheoNXB(int id)
        {
            var sach = _context.Saches
                .Where(s => s.MaNXB == id)
                .Include(s => s.MaNXBNavigation)
                .ToList();

            ViewBag.TenNXB = _context.NhaXuatBans.Find(id)?.TenNXB;
            return View(sach);
        }



        // ACTION TÌM KIẾM NÂNG CAO
        public IActionResult TimKiemNangCao(string tuKhoa, int? maChuDe, int? maNXB, decimal? giaMin, decimal? giaMax)
        {
            var query = _context.Saches.AsQueryable();

            // Lọc theo từ khóa
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(s => s.TenSach.Contains(tuKhoa) ||
                                          s.TacGia.Contains(tuKhoa));
            }

            // Lọc theo chủ đề
            if (maChuDe.HasValue && maChuDe > 0)
            {
                query = query.Where(s => s.MaChuDe == maChuDe);
            }

            // Lọc theo nhà xuất bản
            if (maNXB.HasValue && maNXB > 0)
            {
                query = query.Where(s => s.MaNXB == maNXB);
            }

            // Lọc theo giá
            if (giaMin.HasValue && giaMin > 0)
            {
                query = query.Where(s => s.GiaBan >= giaMin);
            }
            if (giaMax.HasValue && giaMax > 0)
            {
                query = query.Where(s => s.GiaBan <= giaMax);
            }

            var ketQua = query.OrderByDescending(s => s.NgayCapNhat).ToList();

            var model = new SearchViewModel
            {
                TuKhoa = tuKhoa,
                MaChuDe = maChuDe,
                MaNXB = maNXB,
                GiaMin = giaMin,
                GiaMax = giaMax,
                KetQua = ketQua,
                DanhSachChuDe = _context.ChuDes.ToList(),
                DanhSachNXB = _context.NhaXuatBans.ToList()
            };

            return View(model);
        }
        // Hiển thị chi tiết sách kèm đánh giá
        public IActionResult BookDetail(int id)
        {
            var sach = _context.Saches
                .Include(s => s.MaChuDeNavigation)
                .Include(s => s.MaNXBNavigation)
                .Include(s => s.DanhGias)
                .ThenInclude(d => d.KhachHang)
                .FirstOrDefault(s => s.MaSach == id);

            if (sach == null)
            {
                return NotFound();
            }

            // Tính điểm trung bình
            ViewBag.DiemTrungBinh = sach.DanhGias != null && sach.DanhGias.Any()
                ? Math.Round(sach.DanhGias.Average(d => d.SoSao), 1)
                : 0;

            ViewBag.TongDanhGia = sach.DanhGias?.Count() ?? 0;

            //Lấy sách liên quan
            var sachLienQuan = LaySachLienQuan(sach.MaSach, sach.MaChuDe ?? 0, 4);
            ViewBag.SachLienQuan = sachLienQuan;

            return View(sach);
        }

        // Thêm đánh giá
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThemDanhGia(int maSach, int soSao, string binhLuan)
        {
            var taiKhoan = HttpContext.Session.GetString("TaiKhoan");
            if (string.IsNullOrEmpty(taiKhoan))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để đánh giá!";
                return RedirectToAction("DangNhap", "User");
            }

            var khachHang = _context.KhachHangs.FirstOrDefault(k => k.TaiKhoan == taiKhoan);
            if (khachHang == null)
            {
                return RedirectToAction("DangNhap", "User");
            }

            // Kiểm tra đã đánh giá chưa
            var daDanhGia = _context.DanhGias.Any(d => d.MaSach == maSach && d.MaKH == khachHang.MaKH);
            if (daDanhGia)
            {
                TempData["ErrorMessage"] = "Bạn đã đánh giá sách này rồi!";
                return RedirectToAction("BookDetail", new { id = maSach });
            }

            var danhGia = new DanhGia
            {
                MaSach = maSach,
                MaKH = khachHang.MaKH,
                SoSao = soSao,
                BinhLuan = binhLuan,
                NgayDanhGia = DateTime.Now
            };

            _context.DanhGias.Add(danhGia);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Cảm ơn bạn đã đánh giá!";
            return RedirectToAction("BookDetail", new { id = maSach });
        }
        // Lấy sách liên quan (cùng chủ đề)
        private List<Sach> LaySachLienQuan(int maSach, int maChuDe, int soLuong = 4)
        {
            return _context.Saches
                .Where(s => s.MaChuDe == maChuDe && s.MaSach != maSach)
                .OrderByDescending(s => s.NgayCapNhat)
                .Take(soLuong)
                .ToList();
        }
    }
}