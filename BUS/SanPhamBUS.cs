using System.Collections.Generic;
using _20233801_nguyenhangiang_lab11.Models;

namespace _20233801_nguyenhangiang_lab11.BUS
{
    public class SanPhamBUS
    {
        private List<SanPham> ds = new List<SanPham>();

        public SanPhamBUS()
        {
            Them(new SanPham("SP01", "Bút bi", 5000, 100));
            Them(new SanPham("SP02", "Vở học sinh", 12000, 50));
            Them(new SanPham("SP03", "Máy tính Casio", 350000, 10));
        }

        public void Them(SanPham sp)
        {
            ds.Add(sp);
        }

        public bool XoaTheoMa(string maSP)
        {
            SanPham sp = TimTheoMa(maSP);

            if (sp == null)
                return false;

            ds.Remove(sp);
            return true;
        }

        public SanPham TimTheoMa(string maSP)
        {
            foreach (SanPham sp in ds)
            {
                if (sp.MaSP.Equals(maSP, System.StringComparison.OrdinalIgnoreCase))
                    return sp;
            }

            return null;
        }

        public double TinhTongTienTonKho()
        {
            double tong = 0;

            foreach (SanPham sp in ds)
            {
                tong += sp.ThanhTien;
            }

            return tong;
        }

        public List<SanPham> LayDanhSach()
        {
            return ds;
        }
    }
}