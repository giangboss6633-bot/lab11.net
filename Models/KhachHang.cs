namespace _20233801_nguyenhangiang_lab11.Models
{
    public class KhachHang
    {
        public string MaKH { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }

        public KhachHang(string maKH, string hoTen, string soDienThoai, string diaChi)
        {
            MaKH = maKH;
            HoTen = hoTen;
            SoDienThoai = soDienThoai;
            DiaChi = diaChi;
        }
    }
}