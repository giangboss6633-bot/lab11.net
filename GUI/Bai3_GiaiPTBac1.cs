using System;
using System.Drawing;
using System.Windows.Forms;
using _20233801_nguyenhangiang_lab11.BUS;

namespace _20233801_nguyenhangiang_lab11.GUI
{
    public partial class Bai3_GiaiPTBac1 : Form
    {
        private Label lblTieuDe, lblA, lblB, lblKetQua;
        private TextBox txtA, txtB, txtKetQua;
        private Button btnGiai, btnLamMoi, btnDong;

        public Bai3_GiaiPTBac1()
        {
            TaoGiaoDien();
            DangKySuKien();
        }

        private void TaoGiaoDien()
        {
            Text = "Bài 3 - Giải phương trình bậc nhất";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(600, 360);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 3 - GIẢI PHƯƠNG TRÌNH BẬC NHẤT ax + b = 0";
            lblTieuDe.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(35, 25);

            lblA = TaoLabel("Hệ số a:", 50, 90);
            txtA = TaoTextBox(170, 86);

            lblB = TaoLabel("Hệ số b:", 50, 135);
            txtB = TaoTextBox(170, 131);

            lblKetQua = TaoLabel("Kết quả:", 50, 180);
            txtKetQua = TaoTextBox(170, 176);
            txtKetQua.ReadOnly = true;

            btnGiai = TaoButton("Giải PT", 50, 240);
            btnLamMoi = TaoButton("Làm mới", 210, 240);
            btnDong = TaoButton("Đóng", 370, 240);

            Controls.Add(lblTieuDe);
            Controls.Add(lblA);
            Controls.Add(txtA);
            Controls.Add(lblB);
            Controls.Add(txtB);
            Controls.Add(lblKetQua);
            Controls.Add(txtKetQua);
            Controls.Add(btnGiai);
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
                Size = new Size(300, 28),
                Location = new Point(x, y)
            };
        }

        private Button TaoButton(string text, int x, int y)
        {
            return new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(130, 38),
                Location = new Point(x, y)
            };
        }

        private void DangKySuKien()
        {
            btnGiai.Click += BtnGiai_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnDong.Click += (s, e) => Close();
        }

        private void BtnGiai_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtA.Text, out double a) ||
                !double.TryParse(txtB.Text, out double b))
            {
                MessageBox.Show("Vui lòng nhập hệ số a và b là số hợp lệ.",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            PhuongTrinhBUS bus = new PhuongTrinhBUS();
            txtKetQua.Text = bus.GiaiPTBac1(a, b);
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtKetQua.Clear();
            txtA.Focus();
        }
    }
}