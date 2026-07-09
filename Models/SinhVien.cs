namespace _20233801_nguyenhangiang_lab11.Models
{
    public class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public string Lop { get; set; }
        public double DiemTB { get; set; }

        public SinhVien(string maSV, string hoTen, string lop, double diemTB)
        {
            MaSV = maSV;
            HoTen = hoTen;
            Lop = lop;
            DiemTB = diemTB;
        }
    }
}