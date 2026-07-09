namespace _20233801_nguyenhangiang_lab11.Models
{
    public class DiemSinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public double DiemCC { get; set; }
        public double DiemGK { get; set; }
        public double DiemCK { get; set; }
        public double DiemTongKet { get; set; }
        public string XepLoai { get; set; }

        public DiemSinhVien(string maSV, string hoTen, double diemCC, double diemGK,
            double diemCK, double diemTongKet, string xepLoai)
        {
            MaSV = maSV;
            HoTen = hoTen;
            DiemCC = diemCC;
            DiemGK = diemGK;
            DiemCK = diemCK;
            DiemTongKet = diemTongKet;
            XepLoai = xepLoai;
        }
    }
}