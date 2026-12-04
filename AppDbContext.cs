using Microsoft.EntityFrameworkCore;

namespace WebAPI_SuaChua_HoTen_MaSinhVien.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<ThietBi> ThietBis { get; set; }
        public DbSet<PhieuSuaChua> PhieuSuaChuas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PhieuSuaChua>()
                .HasOne(p => p.ThietBi).WithMany(t => t.PhieuSuaChuas)
                .HasForeignKey(p => p.MaThietBi).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ThietBi>().HasData(
                new ThietBi { MaThietBi = 1, TenThietBi = "Máy tính Dell", LoaiThietBi = "Máy tính", ViTri = "Phòng 101" },
                new ThietBi { MaThietBi = 2, TenThietBi = "Máy in HP", LoaiThietBi = "Máy in", ViTri = "Phòng 102" },
                new ThietBi { MaThietBi = 3, TenThietBi = "Máy chiếu Epson", LoaiThietBi = "Máy chiếu", ViTri = "Phòng 103" }
            );

            modelBuilder.Entity<PhieuSuaChua>().HasData(
                new PhieuSuaChua { MaPhieu = 1, NgayTiepNhan = new DateTime(2026, 1, 5), ChiPhiSua = 500000, TrangThai = "Đã sửa", MaThietBi = 1 },
                new PhieuSuaChua { MaPhieu = 2, NgayTiepNhan = new DateTime(2026, 2, 10), ChiPhiSua = 300000, TrangThai = "Đang sửa", MaThietBi = 2 },
                new PhieuSuaChua { MaPhieu = 3, NgayTiepNhan = new DateTime(2026, 3, 15), ChiPhiSua = 1200000, TrangThai = "Đã sửa", MaThietBi = 3 }
            );
        }
    }
}
