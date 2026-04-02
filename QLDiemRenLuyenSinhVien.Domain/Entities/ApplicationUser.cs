using Microsoft.AspNetCore.Identity;

namespace QLDiemRenLuyenSinhVien.src.QLDiemRenLuyenSinhVien.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public required string VaiTro { get; set; }
        public int? SinhVienID { get; set; }
        public SinhVien? SinhVien { get; set; }
        public int? NhanVienID { get; set; }
        public NhanVien? NhanVien { get; set; }
        public DateTime? LastLogin { get; set; }
    }
}
