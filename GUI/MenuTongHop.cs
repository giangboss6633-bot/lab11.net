using System;
using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab11.GUI
{
    public class MenuTongHop : Form
    {
        public MenuTongHop()
        {
            TaoGiaoDien();
        }

        private void TaoGiaoDien()
        {
            Text = "LAB 11 - MENU TỔNG HỢP";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(560, 700);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label lbl = new Label();
            lbl.Text = "LAB 11 - WINDOWS FORMS MÔ HÌNH 3 LỚP";
            lbl.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lbl.AutoSize = true;
            lbl.Location = new Point(35, 20);

            Controls.Add(lbl);

            string[] tenBai =
            {
                "Bài 1 - Giới thiệu mô hình 3 lớp",
                "Bài 2 - Tính tổng hai số",
                "Bài 3 - Giải phương trình bậc nhất",
                "Bài 4 - Quản lý sinh viên",
                "Bài 5 - Tìm kiếm sinh viên",
                "Bài 6 - Quản lý điểm",
                "Bài 7 - Quản lý sản phẩm",
                "Bài 8 - Quản lý nhân viên",
                "Bài 9 - Quản lý sách",
                "Bài 10 - Mini Project"
            };

            for (int i = 0; i < tenBai.Length; i++)
            {
                Button btn = new Button();

                btn.Text = tenBai[i];
                btn.Size = new Size(420, 42);
                btn.Location = new Point(55, 75 + i * 52);
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.Tag = i + 1;

                btn.Click += Btn_Click;

                Controls.Add(btn);
            }

            Button btnThoat = new Button();
            btnThoat.Text = "Thoát";
            btnThoat.Size = new Size(150, 42);
            btnThoat.Location = new Point(190, 610);
            btnThoat.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnThoat.Click += (s, e) => Close();

            Controls.Add(btnThoat);
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            switch ((int)btn.Tag)
            {
                case 1:
                    new Bai1_GUIBusDAL().ShowDialog();
                    break;

                case 2:
                    new Bai2_TinhTong().ShowDialog();
                    break;

                case 3:
                    new Bai3_GiaiPTBac1().ShowDialog();
                    break;

                case 4:
                    new Bai4_QuanLySinhVien().ShowDialog();
                    break;

                case 5:
                    new Bai5_TimSinhVien().ShowDialog();
                    break;

                case 6:
                    new Bai6_QuanLyDiem().ShowDialog();
                    break;

                case 7:
                    new Bai7_QuanLySanPham().ShowDialog();
                    break;

                case 8:
                    new Bai8_QuanLyNhanVien().ShowDialog();
                    break;

                case 9:
                    new Bai9_QuanLySach().ShowDialog();
                    break;

                case 10:
                    new Bai10_MiniProject().ShowDialog();
                    break;
            }
        }
    }
}