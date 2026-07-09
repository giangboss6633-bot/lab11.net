using System;
using System.Collections.Generic;
using _20233801_nguyenhangiang_lab11.Models;

namespace _20233801_nguyenhangiang_lab11.BUS
{
    public class DiemBUS
    {
        private List<DiemSinhVien> ds = new List<DiemSinhVien>();

        public double TinhDiemTongKet(double diemCC, double diemGK, double diemCK)
        {
            double tongKet = diemCC * 0.1 + diemGK * 0.3 + diemCK * 0.6;
            return Math.Round(tongKet, 2);
        }

        public string XepLoai(double diemTongKet)
        {
            if (diemTongKet >= 8)
                return "Giỏi";

            if (diemTongKet >= 6.5)
                return "Khá";

            if (diemTongKet >= 5)
                return "Trung bình";

            return "Không đạt";
        }

        public void Them(string maSV, string hoTen, double diemCC, double diemGK, double diemCK)
        {
            double tongKet = TinhDiemTongKet(diemCC, diemGK, diemCK);
            string xepLoai = XepLoai(tongKet);

            DiemSinhVien diem = new DiemSinhVien(
                maSV, hoTen, diemCC, diemGK, diemCK, tongKet, xepLoai
            );

            ds.Add(diem);
        }

        public List<DiemSinhVien> LayDanhSach()
        {
            return ds;
        }
    }
}