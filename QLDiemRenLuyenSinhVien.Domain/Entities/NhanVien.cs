namespace QLDiemRenLuyenSinhVien.src.QLDiemRenLuyenSinhVien.Domain.Entities
{
    public class NhanVien
    {
        public int NhanVienID { get; set; }
        public string? MaNV { get; set; }
        public string? HoTen { get; set; }
        public string? Email { get; set; }
        public int KhoaID { get; set; }
        public Khoa? Khoa { get; set; }
        public string? ChucVu { get; set; }
    }
}
