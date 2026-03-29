using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NguyenBuiDangKhoa.SachOnline.Models;

namespace NguyenBuiDangKhoa.SachOnline.Controllers
{
    public class AdminController : Controller
    {
        private readonly SachOnlineContext _context;

        public AdminController(SachOnlineContext context)
        {
            _context = context;
        }

        // Kiểm tra quyền Admin
        private bool IsAdmin()
        {
            var taiKhoan = HttpContext.Session.GetString("TaiKhoan");
            if (string.IsNullOrEmpty(taiKhoan)) return false;

            var khachHang = _context.KhachHangs.FirstOrDefault(k => k.TaiKhoan == taiKhoan);
            return khachHang != null && khachHang.PhanQuyen == 1;
        }

        // Dashboard
        public IActionResult Index()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            var model = new DashboardViewModel();

            // Tổng quan
            model.TongSach = _context.Saches.Count();
            model.TongDonHang = _context.DonDatHangs?.Count() ?? 0;
            model.TongDoanhThu = _context.DonDatHangs?.Sum(d => d.TongTien) ?? 0;
            model.TongKhachHang = _context.KhachHangs.Count();
            // Thống kê trạng thái đơn hàng
            ViewBag.DonHangChuaXuLy = _context.DonDatHangs?.Count(d => d.TinhTrang == 0) ?? 0;
            ViewBag.DonHangDaXuLy = _context.DonDatHangs?.Count(d => d.TinhTrang == 1) ?? 0;
            ViewBag.DonHangDaGiao = _context.DonDatHangs?.Count(d => d.TinhTrang == 2) ?? 0;
            // Sách mới tháng này
            var firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            model.SachMoiThang = _context.Saches.Count(s => s.NgayCapNhat >= firstDayOfMonth);
            model.DoanhThuThangNay = _context.DonDatHangs?.Where(d => d.NgayDat >= firstDayOfMonth).Sum(d => d.TongTien) ?? 0;
            model.KhachMoiThang = _context.KhachHangs.Count(k => k.NgaySinh >= firstDayOfMonth);
            model.DaGiao = _context.DonDatHangs?.Count(d => d.TinhTrang == 2) ?? 0;

            // Doanh thu 7 ngày qua
            model.DoanhThuTheoNgay = new List<decimal>();
            model.NgayTrongTuan = new List<string>();

            for (int i = 6; i >= 0; i--)
            {
                var ngay = DateTime.Now.AddDays(-i);
                var doanhThu = _context.DonDatHangs?.Where(d => d.NgayDat.Date == ngay.Date).Sum(d => d.TongTien) ?? 0;
                model.DoanhThuTheoNgay.Add(doanhThu);
                model.NgayTrongTuan.Add(ngay.ToString("dd/MM"));
            }

            // Top 5 sách bán chạy
            model.TopSachBanChay = _context.Saches
                .Where(s => s.SoLuongBan > 0)
                .OrderByDescending(s => s.SoLuongBan)
                .Take(5)
                .Select(s => new TopSachBanChayItem { TenSach = s.TenSach, SoLuongBan = s.SoLuongBan ?? 0 })
                .ToList();

            // Trạng thái đơn hàng
            model.DonHangChuaXuLy = _context.DonDatHangs?.Count(d => d.TinhTrang == 0) ?? 0;
            model.DonHangDaXuLy = _context.DonDatHangs?.Count(d => d.TinhTrang == 1) ?? 0;
            model.DonHangDaGiao = _context.DonDatHangs?.Count(d => d.TinhTrang == 2) ?? 0;

            return View(model);
        }

        // Quản lý sách
        public IActionResult QuanLySach()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            var sach = _context.Saches
                .Include(s => s.MaChuDeNavigation)
                .Include(s => s.MaNXBNavigation)
                .ToList();

            return View(sach);
        }

        // Thêm sách
        [HttpGet]
        public IActionResult ThemSach()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            ViewBag.ChuDe = _context.ChuDes.ToList();
            ViewBag.NXB = _context.NhaXuatBans.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult ThemSach(Sach sach, IFormFile AnhBiaFile)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            if (AnhBiaFile != null && AnhBiaFile.Length > 0)
            {
                var fileName = Path.GetFileName(AnhBiaFile.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    AnhBiaFile.CopyTo(stream);
                }
                sach.AnhBia = fileName;
            }
            else
            {
                sach.AnhBia = "default.jpg";
            }

            sach.NgayCapNhat = DateTime.Now;
            _context.Saches.Add(sach);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Thêm sách thành công!";
            return RedirectToAction("QuanLySach");
        }

        // Xóa sách
        public IActionResult XoaSach(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            var sach = _context.Saches.Find(id);
            if (sach != null)
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", sach.AnhBia);
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);

                _context.Saches.Remove(sach);
                _context.SaveChanges();
            }
            return RedirectToAction("QuanLySach");
        }

        // Quản lý chủ đề
        public IActionResult QuanLyChuDe()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            var chuDe = _context.ChuDes.ToList();
            return View(chuDe);
        }

        [HttpPost]
        public IActionResult ThemChuDe(string tenChuDe)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            if (!string.IsNullOrEmpty(tenChuDe))
            {
                _context.ChuDes.Add(new ChuDe { TenChuDe = tenChuDe });
                _context.SaveChanges();
            }
            return RedirectToAction("QuanLyChuDe");
        }

        public IActionResult XoaChuDe(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            var chuDe = _context.ChuDes.Find(id);
            if (chuDe != null)
            {
                _context.ChuDes.Remove(chuDe);
                _context.SaveChanges();
            }
            return RedirectToAction("QuanLyChuDe");
        }

        // Quản lý NXB
        public IActionResult QuanLyNXB()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            var nxb = _context.NhaXuatBans.ToList();
            return View(nxb);
        }

        [HttpPost]
        public IActionResult ThemNXB(NhaXuatBan nxb)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            _context.NhaXuatBans.Add(nxb);
            _context.SaveChanges();
            return RedirectToAction("QuanLyNXB");
        }

        public IActionResult XoaNXB(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            var nxb = _context.NhaXuatBans.Find(id);
            if (nxb != null)
            {
                _context.NhaXuatBans.Remove(nxb);
                _context.SaveChanges();
            }
            return RedirectToAction("QuanLyNXB");
        }

        // Quản lý đơn hàng
        public IActionResult QuanLyDonHang()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            var donHang = _context.DonDatHangs
                .Include(d => d.KhachHang)
                .OrderByDescending(d => d.NgayDat)
                .ToList();
            return View(donHang);
        }

        public IActionResult CapNhatTrangThai(int id, int trangThai)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            var donHang = _context.DonDatHangs.Find(id);
            if (donHang != null)
            {
                donHang.TinhTrang = trangThai;
                _context.SaveChanges();
            }
            return RedirectToAction("QuanLyDonHang");
        }
        // =============================================
        // THỐNG KÊ DOANH THU
        // =============================================
        public IActionResult ThongKeDoanhThu()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            // Thống kê doanh thu theo tháng (12 tháng gần nhất)
            var doanhThuThang = new List<dynamic>();

            for (int i = 11; i >= 0; i--)
            {
                var thang = DateTime.Now.AddMonths(-i);
                var ngayDauThang = new DateTime(thang.Year, thang.Month, 1);
                var ngayCuoiThang = ngayDauThang.AddMonths(1).AddDays(-1);

                var tongDoanhThu = _context.DonDatHangs?
                    .Where(d => d.NgayDat >= ngayDauThang && d.NgayDat <= ngayCuoiThang)
                    .Sum(d => d.TongTien) ?? 0;

                doanhThuThang.Add(new
                {
                    Thang = thang.ToString("MM/yyyy"),
                    DoanhThu = tongDoanhThu
                });
            }

            ViewBag.DoanhThuThang = doanhThuThang;

            // Tổng quan
            ViewBag.TongDoanhThu = _context.DonDatHangs?.Sum(d => d.TongTien) ?? 0;
            ViewBag.TongDonHang = _context.DonDatHangs?.Count() ?? 0;
            ViewBag.TongKhachHang = _context.KhachHangs.Count();
            ViewBag.TongSachDaBan = _context.ChiTietDonHangs?.Sum(ct => ct.SoLuong) ?? 0;

            // Top 5 sách bán chạy
            var topSachBanChay = _context.ChiTietDonHangs?
                .GroupBy(ct => ct.MaSach)
                .Select(g => new
                {
                    MaSach = g.Key,
                    TenSach = g.FirstOrDefault().Sach.TenSach,
                    SoLuong = g.Sum(ct => ct.SoLuong),
                    DoanhThu = g.Sum(ct => ct.SoLuong * ct.DonGia)
                })
                .OrderByDescending(x => x.SoLuong)
                .Take(5)
                .ToList();

            ViewBag.TopSachBanChay = topSachBanChay;

            return View();
        }
        // Quản lý khách hàng
        public IActionResult QuanLyKhachHang(string tuKhoa = "")
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            var khachHang = _context.KhachHangs.AsQueryable();

            // Tìm kiếm theo tên, tài khoản, email, điện thoại
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                khachHang = khachHang.Where(k => k.HoTen.Contains(tuKhoa) ||
                                                  k.TaiKhoan.Contains(tuKhoa) ||
                                                  (k.Email != null && k.Email.Contains(tuKhoa)) ||
                                                  (k.DienThoai != null && k.DienThoai.Contains(tuKhoa)));
            }

            var result = khachHang.OrderByDescending(k => k.MaKH).ToList();

            ViewBag.TuKhoa = tuKhoa;
            ViewBag.SoLuong = result.Count;

            return View(result);
        }
        //Xóa khách hàng
        public IActionResult XoaKhachHang(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            var kh = _context.KhachHangs.Find(id);
            if (kh != null)
            {
                // Kiểm tra xem khách hàng có đơn hàng không
                var hasOrders = _context.DonDatHangs.Any(d => d.MaKH == id);
                if (hasOrders)
                {
                    TempData["ErrorMessage"] = "Không thể xóa khách hàng đã có đơn hàng!";
                    return RedirectToAction("QuanLyKhachHang");
                }

                _context.KhachHangs.Remove(kh);
                _context.SaveChanges();
                TempData["SuccessMessage"] = $"Xóa khách hàng {kh.HoTen} thành công!";
            }

            return RedirectToAction("QuanLyKhachHang");
        }
        // GET: Sửa sách
        // Sửa sách
        [HttpGet]
        public IActionResult SuaSach(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            var sach = _context.Saches.Find(id);
            if (sach == null) return NotFound();

            ViewBag.ChuDe = _context.ChuDes.ToList();
            ViewBag.NXB = _context.NhaXuatBans.ToList();
            return View(sach);
        }

        [HttpPost]
        public IActionResult SuaSach(Sach sach, IFormFile AnhBiaFile)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "SachOnline");

            var sachCu = _context.Saches.Find(sach.MaSach);
            if (sachCu == null) return NotFound();

            // Cập nhật thông tin
            sachCu.TenSach = sach.TenSach;
            sachCu.TacGia = sach.TacGia;
            sachCu.MaChuDe = sach.MaChuDe;
            sachCu.MaNXB = sach.MaNXB;
            sachCu.GiaBan = sach.GiaBan;
            sachCu.SoLuongBan = sach.SoLuongBan;
            sachCu.MoTa = sach.MoTa;

            if (AnhBiaFile != null && AnhBiaFile.Length > 0)
            {
                // Xóa ảnh cũ
                var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", sachCu.AnhBia);
                if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);

                // Upload ảnh mới
                var fileName = Path.GetFileName(AnhBiaFile.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    AnhBiaFile.CopyTo(stream);
                }

                sachCu.AnhBia = fileName;
            }

            _context.SaveChanges();
            return RedirectToAction("QuanLySach");
        }
    }
}