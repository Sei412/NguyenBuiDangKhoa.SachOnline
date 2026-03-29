using Microsoft.EntityFrameworkCore;

namespace NguyenBuiDangKhoa.SachOnline.Models
{
    public class SachOnlineContext : DbContext
    {
        public SachOnlineContext(DbContextOptions<SachOnlineContext> options)
            : base(options)
        {
        }

        public DbSet<Sach> Saches { get; set; }
        public DbSet<ChuDe> ChuDes { get; set; }
        public DbSet<NhaXuatBan> NhaXuatBans { get; set; }
        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<DonDatHang> DonDatHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public DbSet<Banner> Banners { get; set; }
        public DbSet<DanhGia> DanhGias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Sach>().ToTable("SACH");
            modelBuilder.Entity<ChuDe>().ToTable("CHUDE");
            modelBuilder.Entity<NhaXuatBan>().ToTable("NHAXUATBAN");
            modelBuilder.Entity<KhachHang>().ToTable("KHACHHANG");
            modelBuilder.Entity<DonDatHang>().ToTable("DONDATHANG");
            modelBuilder.Entity<ChiTietDonHang>().ToTable("CHITIETDONDATHANG");
            modelBuilder.Entity<Banner>().ToTable("BANNER");
            modelBuilder.Entity<DanhGia>().ToTable("DANHGIA");
        }
    }
}