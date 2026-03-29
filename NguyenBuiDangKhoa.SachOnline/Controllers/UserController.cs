using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NguyenBuiDangKhoa.SachOnline.Models;

namespace NguyenBuiDangKhoa.SachOnline.Controllers
{
    public class UserController : Controller
    {
        private readonly SachOnlineContext _context;

        public UserController(SachOnlineContext context)
        {
            _context = context;
        }

        // GET: /User/DangKy
        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }

        // POST: /User/DangKy
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangKy(KhachHang kh, string MatKhauNL)
        {
            // Kiểm tra validation từ Model
            if (ModelState.IsValid)
            {
                // Kiểm tra tên đăng nhập đã tồn tại
                var existingUser = _context.KhachHangs.FirstOrDefault(u => u.TaiKhoan == kh.TaiKhoan);
                if (existingUser != null)
                {
                    ModelState.AddModelError("TaiKhoan", "Tên đăng nhập đã tồn tại");
                    return View(kh);
                }

                // ✅ Kiểm tra mật khẩu nhập lại
                if (kh.MatKhau != MatKhauNL)
                {
                    ModelState.AddModelError("MatKhau", "Mật khẩu xác nhận không khớp");
                    return View(kh);
                }

                _context.KhachHangs.Add(kh);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("DangNhap");
            }

            return View(kh);
        }

        // GET: /User/DangNhap
        [HttpGet]
        public IActionResult DangNhap()
        {
            return View();
        }

        // POST: /User/DangNhap
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangNhap(string TenDN, string MatKhau)
        {
            if (string.IsNullOrEmpty(TenDN))
            {
                ViewData["Err1"] = "Phải nhập tên đăng nhập";
            }
            else if (string.IsNullOrEmpty(MatKhau))
            {
                ViewBag.Err2 = "Phải nhập mật khẩu";
            }
            else
            {
                var kh = _context.KhachHangs
                    .FirstOrDefault(u => u.TaiKhoan == TenDN && u.MatKhau == MatKhau);

                if (kh == null)
                {
                    ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng";
                }
                else
                {
                    // Đăng nhập thành công - LƯU SESSION
                    HttpContext.Session.SetString("TaiKhoan", TenDN);
                    HttpContext.Session.SetInt32("MaKH", kh.MaKH);
                    HttpContext.Session.SetInt32("PhanQuyen", kh.PhanQuyen ?? 0);

                    // Kiểm tra có ReturnUrl không
                    var returnUrl = HttpContext.Session.GetString("ReturnUrl");
                    if (!string.IsNullOrEmpty(returnUrl))
                    {
                        HttpContext.Session.Remove("ReturnUrl");
                        return Redirect(returnUrl);
                    }

                    return RedirectToAction("Index", "SachOnline");
                }
            }
            return View();
        }
        // =============================================
        // ĐĂNG XUẤT
        // =============================================
        public IActionResult DangXuat()
        {
            // Xóa tất cả thông tin trong Session
            HttpContext.Session.Clear(); // Cách này xóa toàn bộ session

            // Hoặc xóa từng cái (tùy chọn)
            // HttpContext.Session.Remove("TaiKhoan");
            // HttpContext.Session.Remove("MaKH");
            // HttpContext.Session.Remove("PhanQuyen");
            // HttpContext.Session.Remove("GioHang");

            // Thêm thông báo (tùy chọn)
            TempData["SuccessMessage"] = "Đăng xuất thành công!";

            // Chuyển về trang chủ
            return RedirectToAction("Index", "SachOnline");
        }
        // =============================================
        // THÔNG TIN CÁ NHÂN
        // =============================================
        public IActionResult ThongTinCaNhan()
        {
            var taiKhoan = HttpContext.Session.GetString("TaiKhoan");
            if (string.IsNullOrEmpty(taiKhoan))
            {
                return RedirectToAction("DangNhap", "User");
            }

            var khachHang = _context.KhachHangs.FirstOrDefault(k => k.TaiKhoan == taiKhoan);
            if (khachHang == null)
            {
                return RedirectToAction("DangNhap", "User");
            }

            return View(khachHang);
        }

        // =============================================
        // CẬP NHẬT THÔNG TIN CÁ NHÂN
        // =============================================
        [HttpPost]
        public IActionResult CapNhatThongTin(KhachHang kh)
        {
            var taiKhoan = HttpContext.Session.GetString("TaiKhoan");
            if (string.IsNullOrEmpty(taiKhoan))
            {
                return RedirectToAction("DangNhap", "User");
            }

            var khachHang = _context.KhachHangs.FirstOrDefault(k => k.TaiKhoan == taiKhoan);
            if (khachHang == null)
            {
                return RedirectToAction("DangNhap", "User");
            }

            // Cập nhật thông tin
            khachHang.HoTen = kh.HoTen;
            khachHang.Email = kh.Email;
            khachHang.DiaChi = kh.DiaChi;
            khachHang.DienThoai = kh.DienThoai;
            khachHang.NgaySinh = kh.NgaySinh;

            _context.SaveChanges();

            TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("ThongTinCaNhan");
        }

        // =============================================
        // LỊCH SỬ MUA HÀNG
        // =============================================
        public IActionResult LichSuMuaHang()
        {
            var taiKhoan = HttpContext.Session.GetString("TaiKhoan");
            if (string.IsNullOrEmpty(taiKhoan))
            {
                return RedirectToAction("DangNhap", "User");
            }

            var khachHang = _context.KhachHangs.FirstOrDefault(k => k.TaiKhoan == taiKhoan);
            if (khachHang == null)
            {
                return RedirectToAction("DangNhap", "User");
            }

            var donHang = _context.DonDatHangs
                .Include(d => d.ChiTietDonHangs)
                .ThenInclude(ct => ct.Sach)
                .Where(d => d.MaKH == khachHang.MaKH)
                .OrderByDescending(d => d.NgayDat)
                .ToList();

            return View(donHang);
        }

        // =============================================
        // ĐỔI MẬT KHẨU
        // =============================================
        // GET: Đổi mật khẩu
        [HttpGet]
        public IActionResult DoiMatKhau()
        {
            var taiKhoan = HttpContext.Session.GetString("TaiKhoan");
            if (string.IsNullOrEmpty(taiKhoan))
            {
                return RedirectToAction("DangNhap", "User");
            }
            return View();
        }

        // POST: Đổi mật khẩu
        [HttpPost]
        public IActionResult DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            var taiKhoan = HttpContext.Session.GetString("TaiKhoan");
            if (string.IsNullOrEmpty(taiKhoan))
            {
                return RedirectToAction("DangNhap", "User");
            }

            var khachHang = _context.KhachHangs.FirstOrDefault(k => k.TaiKhoan == taiKhoan);
            if (khachHang == null)
            {
                return RedirectToAction("DangNhap", "User");
            }

            // Kiểm tra mật khẩu cũ
            if (khachHang.MatKhau != matKhauCu)
            {
                ViewBag.Error = "Mật khẩu cũ không đúng!";
                return View();
            }

            // Kiểm tra độ dài mật khẩu mới
            if (string.IsNullOrEmpty(matKhauMoi) || matKhauMoi.Length < 6)
            {
                ViewBag.Error = "Mật khẩu mới phải có ít nhất 6 ký tự!";
                return View();
            }

            // Kiểm tra xác nhận mật khẩu
            if (matKhauMoi != xacNhanMatKhau)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                return View();
            }

            // Cập nhật mật khẩu
            khachHang.MatKhau = matKhauMoi;
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Đổi mật khẩu thành công! Vui lòng đăng nhập lại.";
            return RedirectToAction("DangXuat", "User");
        }
    }
}