using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QLDiemRenLuyenSinhVien.src.QLDiemRenLuyenSinhVien.Domain.Entities;

namespace QLDiemRenLuyenSinhVien.src.QLDiemRenLuyenSinhVien.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Truong> Truong { get; set; }
        public DbSet<Khoa> Khoa { get; set; }
        public DbSet<NienKhoa> NienKhoa { get; set; }
        public DbSet<Lop> Lop { get; set; }
        public DbSet<HocKy> HocKy { get; set; }
        public DbSet<SinhVien> SinhVien { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<NhomTieuChi> NhomTieuChi { get; set; }
        public DbSet<TieuChi> TieuChi { get; set; }
        public DbSet<PhieuDanhGia> PhieuDanhGia { get; set; }
        public DbSet<MinhChung> MinhChung { get; set; }
        public DbSet<DiemRenLuyen> DiemRenLuyen { get; set; }
        public DbSet<KetQuaRenLuyen> KetQuaRenLuyen { get; set; }
        public DbSet<BaoCaoDiem> BaoCaoDiem { get; set; }
        public DbSet<ThongKe> ThongKe { get; set; }
        public DbSet<LichSuTrangThai> LichSuTrangThai { get; set; }
        public DbSet<CauHinhTrangThaiHocTap> CauHinhTrangThaiHocTap { get; set; }
        public DbSet<CauHinhVaiTro> CauHinhVaiTro { get; set; }
        public DbSet<CauHinhXepLoai> CauHinhXepLoai { get; set; }
        public DbSet<CauHinhHeThong> CauHinhHeThong { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Cấu hình các mối quan hệ và ràng buộc
            builder.Entity<SinhVien>()
                .HasOne( s => s.Lop)
                .WithMany(l => l.SinhViens)
                .HasForeignKey(s => s.LopID);

            builder.Entity<NhanVien>()
                .HasOne(n => n.Khoa)
                .WithMany(k => k.NhanViens)
                .HasForeignKey(n => n.KhoaID);

            builder.Entity<PhieuDanhGia>()
                .HasOne(p => p.SinhVien)
                .WithMany(s => s.PhieuDanhGias)
                .HasForeignKey(p => p.SinhVienID);

            builder.Entity<PhieuDanhGia>()
                .HasOne(p => p.TieuChi)
                .WithMany(t => t.PhieuDanhGias)
                .HasForeignKey(p => p.TieuChiID);

            builder.Entity<MinhChung>()
                .HasOne(m => m.PhieuDanhGia)
                .WithMany(p => p.MinhChungs)
                .HasForeignKey(m => m.PhieuDanhGiaID);
        }
    }
}
