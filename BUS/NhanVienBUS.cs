using System.Collections.Generic;
using _20233801_nguyenhangiang_lab11.Models;

namespace _20233801_nguyenhangiang_lab11.BUS
{
    public class NhanVienBUS
    {
        private List<NhanVien> ds = new List<NhanVien>();

        public NhanVienBUS()
        {
            Them(new NhanVien("NV01", "Nguyễn Văn An", "IT", 2.5));
            Them(new NhanVien("NV02", "Trần Thị Bình", "Kế toán", 2.2));
            Them(new NhanVien("NV03", "Lê Văn Cường", "Nhân sự", 2.4));
            Them(new NhanVien("NV04", "Phạm Thị Dung", "IT", 3.0));
        }

        public void Them(NhanVien nv)
        {
            ds.Add(nv);
        }

        public List<NhanVien> LayDanhSach()
        {
            return ds;
        }

        public List<NhanVien> TimTheoPhongBan(string phongBan)
        {
            List<NhanVien> ketQua = new List<NhanVien>();

            foreach (NhanVien nv in ds)
            {
                if (nv.PhongBan.Equals(phongBan, System.StringComparison.OrdinalIgnoreCase))
                    ketQua.Add(nv);
            }

            return ketQua;
        }
    }
}