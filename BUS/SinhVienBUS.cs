using System.Collections.Generic;
using _20233801_nguyenhangiang_lab11.Models;

namespace _20233801_nguyenhangiang_lab11.BUS
{
    public class SinhVienBUS
    {
        private List<SinhVien> ds = new List<SinhVien>();

        public SinhVienBUS()
        {
            ds.Add(new SinhVien("SV01", "Nguyễn Văn A", "K11.CNTT", 8.2));
            ds.Add(new SinhVien("SV02", "Trần Thị B", "K11.CNTT", 7.5));
            ds.Add(new SinhVien("SV03", "Lê Văn C", "K12.CNTT", 6.8));
            ds.Add(new SinhVien("SV04", "Phạm Thị D", "K13.CNTT", 8.9));
        }

        public void Them(SinhVien sv)
        {
            ds.Add(sv);
        }

        public List<SinhVien> LayDanhSach()
        {
            return ds;
        }

        public SinhVien TimTheoMa(string ma)
        {
            foreach (SinhVien sv in ds)
            {
                if (sv.MaSV.Equals(ma, System.StringComparison.OrdinalIgnoreCase))
                    return sv;
            }

            return null;
        }
    }
}