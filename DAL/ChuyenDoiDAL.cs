namespace _20233801_nguyenhangiang_lab11.DAL
{
    public static class ChuyenDoiDAL
    {
        public static bool SangSoNguyen(string s, out int n)
        {
            return int.TryParse(s, out n);
        }

        public static bool SangSoThuc(string s, out double n)
        {
            return double.TryParse(s, out n);
        }

        public static bool KiemTraChuoiRong(string s)
        {
            return string.IsNullOrWhiteSpace(s);
        }

        public static bool KiemTraDiem(double diem)
        {
            return diem >= 0 && diem <= 10;
        }

        public static bool KiemTraSoDuong(double so)
        {
            return so > 0;
        }

        public static bool KiemTraSoNguyenDuong(int so)
        {
            return so > 0;
        }
    }
}