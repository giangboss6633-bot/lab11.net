using System;
using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab11.GUI
{
    public partial class Bai1_GUIBusDAL : Form
    {
        private Label lblTieuDe;
        private Label lblSoA;
        private Label lblSoB;
        private Label lblKetQua;

        private TextBox txtSoA;
        private TextBox txtSoB;
        private TextBox txtKetQua;

        private Button btnTinhTong;
        private Button btnLamMoi;
        private Button btnDong;

        public Bai1_GUIBusDAL()
        {
            TaoGiaoDien();
            DangKySuKien();
        }

        private void TaoGiaoDien()
        {
            Text = "Bài 1 - GUI BUS DAL";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(550, 350);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 1 - MÔ HÌNH GUI - BUS - DAL";
            lblTieuDe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(90, 20);

            lblSoA = TaoLabel("Số A:", 40, 80);
            txtSoA = TaoTextBox(150, 76);

            lblSoB = TaoLabel("Số B:", 40, 125);
            txtSoB = TaoTextBox(150, 121);

            lblKetQua = TaoLabel("Kết quả:", 40, 170);
            txtKetQua = TaoTextBox(150, 166);
            txtKetQua.ReadOnly = true;

            btnTinhTong = TaoButton("Tính tổng", 40, 230);
            btnLamMoi = TaoButton("Làm mới", 190, 230);
            btnDong = TaoButton("Đóng", 340, 230);

            Controls.Add(lblTieuDe);

            Controls.Add(lblSoA);
            Controls.Add(txtSoA);

            Controls.Add(lblSoB);
            Controls.Add(txtSoB);

            Controls.Add(lblKetQua);
            Controls.Add(txtKetQua);

            Controls.Add(btnTinhTong);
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
                Size = new Size(120, 40),
                Location = new Point(x, y)
            };
        }

        private void DangKySuKien()
        {
            btnTinhTong.Click += BtnTinhTong_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnDong.Click += (s, e) => Close();
        }

        private void BtnTinhTong_Click(object sender, EventArgs e)
        {
            // Sẽ viết ở bước BUS và DAL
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