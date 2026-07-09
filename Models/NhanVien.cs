namespace _20233801_nguyenhangiang_lab11.Models
{
    public class NhanVien
    {
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string PhongBan { get; set; }
        public double HeSoLuong { get; set; }
        public double Luong { get; set; }

        public NhanVien(string maNV, string hoTen, string phongBan, double heSoLuong)
        {
            MaNV = maNV;
            HoTen = hoTen;
            PhongBan = phongBan;
            HeSoLuong = heSoLuong;
            Luong = heSoLuong * 1800000;
        }
    }
}