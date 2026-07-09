using System.Collections.Generic;
using _20233801_nguyenhangiang_lab11.Models;

namespace _20233801_nguyenhangiang_lab11.BUS
{
    public class KhachHangBUS
    {
        private List<KhachHang> ds = new List<KhachHang>();

        public KhachHangBUS()
        {
            Them(new KhachHang("KH01", "Nguyễn Văn A", "0987654321", "Hà Nội"));
            Them(new KhachHang("KH02", "Trần Thị B", "0977123456", "Bắc Ninh"));
            Them(new KhachHang("KH03", "Lê Văn C", "0966123456", "Hải Phòng"));
        }

        public List<KhachHang> LayDanhSach()
        {
            return ds;
        }

        public void Them(KhachHang kh)
        {
            ds.Add(kh);
        }

        public KhachHang TimTheoMa(string maKH)
        {
            foreach (KhachHang kh in ds)
            {
                if (kh.MaKH.Equals(maKH, System.StringComparison.OrdinalIgnoreCase))
                    return kh;
            }

            return null;
        }

        public bool XoaTheoMa(string maKH)
        {
            KhachHang kh = TimTheoMa(maKH);

            if (kh == null)
                return false;

            ds.Remove(kh);
            return true;
        }
    }
}