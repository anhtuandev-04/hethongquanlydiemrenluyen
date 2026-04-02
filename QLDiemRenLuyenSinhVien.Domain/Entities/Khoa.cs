namespace QLDiemRenLuyenSinhVien.src.QLDiemRenLuyenSinhVien.Domain.Entities
{
    public class Khoa
    {
        public int KhoaID { get; set; }
        public string? TenKhoa { get; set; }
        public int TruongID { get; set; }
        public Truong? Truong { get; set; }
        public string? DiaChi { get; set; }
        public ICollection<Lop>? Lops { get; set; }
        public ICollection<NhanVien>? NhanViens { get; set; }
    }
}
