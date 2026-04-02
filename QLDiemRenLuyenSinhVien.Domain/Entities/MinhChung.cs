namespace QLDiemRenLuyenSinhVien.src.QLDiemRenLuyenSinhVien.Domain.Entities
{
    public class MinhChung
    {
        public int MinhChungID { get; set; }
        public int PhieuDanhGiaID { get; set; }
        public PhieuDanhGia? PhieuDanhGia { get; set; }
        public string? DuongDan { get; set; }
        public string? MoTa { get; set; }
        public DateTime NgayUpload { get; set; }
    }
}
