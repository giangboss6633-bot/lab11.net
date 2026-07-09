using System;
using System.Drawing;
using System.Windows.Forms;
using _20233801_nguyenhangiang_lab11.BUS;
using _20233801_nguyenhangiang_lab11.DAL;

namespace _20233801_nguyenhangiang_lab11.GUI
{
    public partial class Bai2_TinhTong : Form
    {
        private Label lblTieuDe, lblSoA, lblSoB, lblKetQua;
        private TextBox txtSoA, txtSoB, txtKetQua;
        private Button btnTinh, btnLamMoi, btnDong;

        public Bai2_TinhTong()
        {
            TaoGiaoDien();
            DangKySuKien();
        }

        private void TaoGiaoDien()
        {
            Text = "Bài 2 - Tính tổng hai số";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(560, 360);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 2 - TÍNH TỔNG HAI SỐ THEO 3 LỚP";
            lblTieuDe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(55, 25);

            lblSoA = TaoLabel("Số A:", 50, 90);
            txtSoA = TaoTextBox(170, 86);

            lblSoB = TaoLabel("Số B:", 50, 135);
            txtSoB = TaoTextBox(170, 131);

            lblKetQua = TaoLabel("Kết quả:", 50, 180);
            txtKetQua = TaoTextBox(170, 176);
            txtKetQua.ReadOnly = true;

            btnTinh = TaoButton("Tính tổng", 50, 240);
            btnLamMoi = TaoButton("Làm mới", 200, 240);
            btnDong = TaoButton("Đóng", 350, 240);

            Controls.Add(lblTieuDe);
            Controls.Add(lblSoA);
            Controls.Add(txtSoA);
            Controls.Add(lblSoB);
            Controls.Add(txtSoB);
            Controls.Add(lblKetQua);
            Controls.Add(txtKetQua);
            Controls.Add(btnTinh);
            Controls.Add(btnLamMoi);
            Controls.Add(btnDong);
        }

        private Label TaoLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        private TextBox TaoTextBox(int x, int y)
        {
            return new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(250, 28),
                Location = new Point(x, y)
            };
        }

        private Button TaoButton(string text, int x, int y)
        {
            return new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 38),
                Location = new Point(x, y)
            };
        }

        private void DangKySuKien()
        {
            btnTinh.Click += BtnTinh_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnDong.Click += (s, e) => Close();
        }

        private void BtnTinh_Click(object sender, EventArgs e)
        {
            int a, b;

            if (!ChuyenDoiDAL.SangSoNguyen(txtSoA.Text, out a) ||
                !ChuyenDoiDAL.SangSoNguyen(txtSoB.Text, out b))
            {
                MessageBox.Show("Dữ liệu không hợp lệ! Vui lòng nhập số nguyên.",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TinhToanBUS bus = new TinhToanBUS();
            int ketQua = bus.TinhTong(a, b);

            txtKetQua.Text = ketQua.ToString();
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            txtSoA.Clear();
            txtSoB.Clear();
            txtKetQua.Clear();
            txtSoA.Focus();
        }
    }
}