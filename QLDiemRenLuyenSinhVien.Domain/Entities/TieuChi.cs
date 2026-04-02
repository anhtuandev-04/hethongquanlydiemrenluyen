namespace QLDiemRenLuyenSinhVien.src.QLDiemRenLuyenSinhVien.Domain.Entities
{
    public class TieuChi
    {
        public int TieuChiID { get; set; }
        public int NhomTieuChiID { get; set; }
        public NhomTieuChi? NhomTieuChi { get; set; }
        public string? TenTieuChi { get; set; }
        public int DiemToiDa { get; set; }
        public bool YeuCauMinhChung { get; set; }
        public ICollection<PhieuDanhGia>? PhieuDanhGias { get; set; }
    }
}
