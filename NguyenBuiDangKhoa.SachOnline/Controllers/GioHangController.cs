using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;  // THÊM DÒNG NÀY
using NguyenBuiDangKhoa.SachOnline.Models;
using System.Text.Json;

namespace NguyenBuiDangKhoa.SachOnline.Controllers
{
    public class GioHangController : Controller
    {
        private readonly SachOnlineContext _context;

        public GioHangController(SachOnlineContext context)
        {
            _context = context;
        }

        // Lấy giỏ hàng từ Session
        public List<GioHang> LayGioHang()
        {
            var gioHang = HttpContext.Session.GetObjectFromJson<List<GioHang>>("GioHang");
            if (gioHang == null)
            {
                gioHang = new List<GioHang>();
                HttpContext.Session.SetObjectAsJson("GioHang", gioHang);
            }
            return gioHang;
        }

        // Thêm sản phẩm vào giỏ hàng
        public IActionResult ThemGioHang(int ms, string url)
        {
            try
            {
                List<GioHang> gioHang = LayGioHang();

                // Kiểm tra sách đã có trong giỏ chưa
                GioHang sp = gioHang.FirstOrDefault(s => s.MaSach == ms);

                if (sp != null)
                {
                    // Đã có - tăng số lượng
                    sp.SoLuong++;
                }
                else
                {
                    // Chưa có - thêm mới
                    GioHang item = new GioHang(ms, _context);
                    if (item.MaSach > 0)
                    {
                        gioHang.Add(item);
                    }
                }

                // Lưu lại Session
                HttpContext.Session.SetObjectAsJson("GioHang", gioHang);

                TempData["SuccessMessage"] = "Đã thêm sản phẩm vào giỏ hàng!";
                return Redirect(url);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi: " + ex.Message;
                return Redirect(url);
            }
        }

        // Hiển thị giỏ hàng - KIỂM TRA ĐĂNG NHẬP
        public IActionResult GioHang()
        {
            // Kiểm tra đăng nhập
            var taiKhoan = HttpContext.Session.GetString("TaiKhoan");
            if (string.IsNullOrEmpty(taiKhoan))
            {
                // Lưu URL hiện tại để sau khi đăng nhập quay lại
                HttpContext.Session.SetString("ReturnUrl", "/GioHang/GioHang");
                return RedirectToAction("DangNhap", "User");
            }

            List<GioHang> gioHang = LayGioHang();

            if (gioHang.Count == 0)
            {
                ViewBag.ThongBao = "Giỏ hàng trống!";
            }

            ViewBag.TongSoLuong = gioHang.Sum(s => s.SoLuong);
            ViewBag.TongTien = gioHang.Sum(s => s.ThanhTien);

            return View(gioHang);
        }

        // Xóa 1 sản phẩm
        public IActionResult XoaSPKhoiGioHang(int maSach)
        {
            List<GioHang> gioHang = LayGioHang();
            gioHang.RemoveAll(s => s.MaSach == maSach);

            if (gioHang.Count == 0)
            {
                HttpContext.Session.Remove("GioHang");
            }
            else
            {
                HttpContext.Session.SetObjectAsJson("GioHang", gioHang);
            }

            return RedirectToAction("GioHang");
        }

        // Cập nhật số lượng
        [HttpPost]
        public IActionResult CapNhatGioHang(int maSach, int soLuong)
        {
            List<GioHang> gioHang = LayGioHang();

            GioHang sp = gioHang.FirstOrDefault(s => s.MaSach == maSach);
            if (sp != null && soLuong > 0)
            {
                sp.SoLuong = soLuong;
                HttpContext.Session.SetObjectAsJson("GioHang", gioHang);
            }

            return RedirectToAction("GioHang");
        }

        // Xóa toàn bộ giỏ hàng
        public IActionResult XoaGioHang()
        {
            HttpContext.Session.Remove("GioHang");
            return RedirectToAction("Index", "SachOnline");
        }

        // Partial view hiển thị giỏ hàng trên navbar
        public IActionResult GioHangPartial()
        {
            List<GioHang> gioHang = LayGioHang();
            ViewBag.TongSoLuong = gioHang.Sum(s => s.SoLuong);
            ViewBag.TongTien = gioHang.Sum(s => s.ThanhTien);
            return PartialView();
        }

        // =============================================
        // THÊM CÁC ACTION CHO ĐẶT HÀNG
        // =============================================

        // Tính tổng tiền
        public decimal TongTien()
        {
            var gioHang = LayGioHang();
            return gioHang.Sum(s => s.ThanhTien);
        }

        // GET: Đặt hàng
        [HttpGet]
        public IActionResult DatHang()
        {
            // Kiểm tra đăng nhập
            var taiKhoan = HttpContext.Session.GetString("TaiKhoan");
            if (string.IsNullOrEmpty(taiKhoan))
            {
                HttpContext.Session.SetString("ReturnUrl", "/GioHang/DatHang");
                return RedirectToAction("DangNhap", "User");
            }

            // Lấy thông tin khách hàng
            var khachHang = _context.KhachHangs.FirstOrDefault(k => k.TaiKhoan == taiKhoan);
            if (khachHang == null)
            {
                return RedirectToAction("DangNhap", "User");
            }

            // Kiểm tra giỏ hàng có sản phẩm không
            var gioHang = LayGioHang();
            if (gioHang.Count == 0)
            {
                return RedirectToAction("Index", "SachOnline");
            }

            ViewBag.KhachHang = khachHang;
            ViewBag.TongTien = TongTien();
            return View(gioHang);
        }

        // POST: Đặt hàng
        [HttpPost]
        public IActionResult DatHang(DateTime ngayGiao)
        {
            try
            {
                // Kiểm tra đăng nhập
                var taiKhoan = HttpContext.Session.GetString("TaiKhoan");
                if (string.IsNullOrEmpty(taiKhoan))
                {
                    return RedirectToAction("DangNhap", "User");
                }

                // Lấy thông tin khách hàng
                var khachHang = _context.KhachHangs.FirstOrDefault(k => k.TaiKhoan == taiKhoan);
                if (khachHang == null)
                {
                    return RedirectToAction("DangNhap", "User");
                }

                // Lấy giỏ hàng từ Session
                var gioHang = LayGioHang();
                if (gioHang.Count == 0)
                {
                    return RedirectToAction("Index", "SachOnline");
                }

                // Tạo đơn đặt hàng
                var donHang = new DonDatHang
                {
                    MaKH = khachHang.MaKH,
                    NgayDat = DateTime.Now,
                    NgayGiao = ngayGiao,
                    TinhTrang = 0, // 0: Chưa xử lý
                    TongTien = TongTien()
                };

                _context.DonDatHangs.Add(donHang);
                _context.SaveChanges();

                // Lưu chi tiết đơn hàng
                foreach (var item in gioHang)
                {
                    var chiTiet = new ChiTietDonHang
                    {
                        MaDon = donHang.MaDon,
                        MaSach = item.MaSach,
                        SoLuong = item.SoLuong,
                        DonGia = item.DonGia
                    };
                    _context.ChiTietDonHangs.Add(chiTiet);

                    // Cập nhật số lượng bán trong bảng SACH
                    var sach = _context.Saches.Find(item.MaSach);
                    if (sach != null)
                    {
                        sach.SoLuongBan = (sach.SoLuongBan ?? 0) + item.SoLuong;
                    }
                }
                _context.SaveChanges();

                // Xóa giỏ hàng sau khi đặt
                HttpContext.Session.Remove("GioHang");

                TempData["SuccessMessage"] = "Đặt hàng thành công!";
                return RedirectToAction("XacNhanDonHang", new { id = donHang.MaDon });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("GioHang");
            }
        }

        // Xác nhận đơn hàng
        public IActionResult XacNhanDonHang(int id)
        {
            var donHang = _context.DonDatHangs
                .Include(d => d.KhachHang)
                .Include(d => d.ChiTietDonHangs)
                .ThenInclude(ct => ct.Sach)
                .FirstOrDefault(d => d.MaDon == id);

            if (donHang == null)
            {
                return RedirectToAction("Index", "SachOnline");
            }

            return View(donHang);
        }
    }

    // Extension methods để xử lý Session
    public static class SessionExtensions
    {
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}