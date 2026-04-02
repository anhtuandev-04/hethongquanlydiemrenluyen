namespace QLDiemRenLuyenSinhVien.src.QLDiemRenLuyenSinhVien.Domain.Entities
{
    public class Lop
    {
        public int LopID { get; set; }
        public string? TenLop { get; set; }
        public int KhoaID { get; set; }
        public Khoa? Khoa { get; set; }
        public int NienKhoaID { get; set; }
        public NienKhoa? NienKhoa { get; set; }
        public required ICollection<SinhVien> SinhViens { get; set; }
    }
}
