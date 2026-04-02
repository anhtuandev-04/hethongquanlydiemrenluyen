namespace QLDiemRenLuyenSinhVien.src.QLDiemRenLuyenSinhVien.Domain.Entities
{
    public class SinhVien
    {
        public int SinhVienID { get; set; }
        public string? MaSV { get; set; }
        public string? HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public int LopID { get; set; }
        public Lop? Lop { get; set; }
        public string? TrangThai { get; set; }
        public DateTime NgayCapNhatTrangThai { get; set; }
        public string? Email { get; set; }
        public ICollection<PhieuDanhGia>? PhieuDanhGias { get; set; }
    }
}
