using System.Collections.Generic;
using _20233801_nguyenhangiang_lab11.Models;

namespace _20233801_nguyenhangiang_lab11.BUS
{
    public class SachBUS
    {
        private List<Sach> ds = new List<Sach>();

        public SachBUS()
        {
            Them(new Sach("S01", "Lập trình C#", "Nguyễn Văn A", 2021, 10));
            Them(new Sach("S02", "Cơ sở dữ liệu", "Trần Thị B", 2020, 15));
            Them(new Sach("S03", "Windows Forms", "Lê Văn C", 2022, 8));
        }

        public List<Sach> LayDanhSach()
        {
            return ds;
        }

        public void Them(Sach sach)
        {
            ds.Add(sach);
        }

        public bool XoaTheoMa(string maSach)
        {
            Sach sach = TimTheoMa(maSach);

            if (sach == null)
                return false;

            ds.Remove(sach);
            return true;
        }

        public bool Sua(Sach sachMoi)
        {
            Sach sachCu = TimTheoMa(sachMoi.MaSach);

            if (sachCu == null)
                return false;

            sachCu.TenSach = sachMoi.TenSach;
            sachCu.TacGia = sachMoi.TacGia;
            sachCu.NamXuatBan = sachMoi.NamXuatBan;
            sachCu.SoLuong = sachMoi.SoLuong;

            return true;
        }

        public Sach TimTheoMa(string maSach)
        {
            foreach (Sach sach in ds)
            {
                if (sach.MaSach.Equals(maSach, System.StringComparison.OrdinalIgnoreCase))
                    return sach;
            }

            return null;
        }

        public bool KiemTraNamXuatBan(int nam)
        {
            return nam >= 1900 && nam <= System.DateTime.Now.Year;
        }
    }
}