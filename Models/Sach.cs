namespace _20233801_nguyenhangiang_lab11.Models
{
    public class Sach
    {
        public string MaSach { get; set; }
        public string TenSach { get; set; }
        public string TacGia { get; set; }
        public int NamXuatBan { get; set; }
        public int SoLuong { get; set; }

        public Sach(string maSach, string tenSach, string tacGia, int namXuatBan, int soLuong)
        {
            MaSach = maSach;
            TenSach = tenSach;
            TacGia = tacGia;
            NamXuatBan = namXuatBan;
            SoLuong = soLuong;
        }
    }
}