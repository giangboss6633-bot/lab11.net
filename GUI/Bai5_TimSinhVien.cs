using System;
using System.Drawing;
using System.Windows.Forms;
using _20233801_nguyenhangiang_lab11.BUS;
using _20233801_nguyenhangiang_lab11.Models;

namespace _20233801_nguyenhangiang_lab11.GUI
{
    public partial class Bai5_TimSinhVien : Form
    {
        private Label lblTieuDe, lblMaTim, lblKetQua;
        private TextBox txtMaTim;
        private Button btnTim, btnLamMoi, btnDong;
        private DataGridView dgvSinhVien;

        private SinhVienBUS bus = new SinhVienBUS();

        public Bai5_TimSinhVien()
        {
            TaoGiaoDien();
            DangKySuKien();
            HienThiDanhSach();
        }

        private void TaoGiaoDien()
        {
            Text = "Bài 5 - Tìm kiếm sinh viên theo mã";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(900, 540);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 5 - TÌM KIẾM SINH VIÊN THEO MÃ";
            lblTieuDe.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            lblMaTim = TaoLabel("Nhập mã SV:", 30, 90);
            txtMaTim = TaoTextBox(140, 86);

            btnTim = TaoButton("Tìm kiếm", 330, 84);
            btnLamMoi = TaoButton("Làm mới", 470, 84);
            btnDong = TaoButton("Đóng", 610, 84);

            lblKetQua = new Label();
            lblKetQua.Text = "Kết quả: Chưa tìm kiếm";
            lblKetQua.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblKetQua.AutoSize = true;
            lblKetQua.Location = new Point(30, 140);

            dgvSinhVien = new DataGridView();
            dgvSinhVien.Location = new Point(30, 190);
            dgvSinhVien.Size = new Size(820, 260);
            dgvSinhVien.Font = new Font("Segoe UI", 10);
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;

            Controls.Add(lblTieuDe);
            Controls.Add(lblMaTim);
            Controls.Add(txtMaTim);
            Controls.Add(btnTim);
            Controls.Add(btnLamMoi);
            Controls.Add(btnDong);
            Controls.Add(lblKetQua);
            Controls.Add(dgvSinhVien);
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
                Size = new Size(170, 28),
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
            btnTim.Click += BtnTim_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnDong.Click += (s, e) => Close();
        }

        private void HienThiDanhSach()
        {
            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = bus.LayDanhSach();

            dgvSinhVien.Columns["MaSV"].HeaderText = "Mã SV";
            dgvSinhVien.Columns["HoTen"].HeaderText = "Họ tên";
            dgvSinhVien.Columns["Lop"].HeaderText = "Lớp";
            dgvSinhVien.Columns["DiemTB"].HeaderText = "Điểm TB";
        }

        private void BtnTim_Click(object sender, EventArgs e)
        {
            string ma = txtMaTim.Text.Trim();

            if (ma == "")
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên cần tìm.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SinhVien sv = bus.TimTheoMa(ma);

            if (sv == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên!",
                    "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblKetQua.Text = "Kết quả: Không tìm thấy sinh viên có mã " + ma;
            }
            else
            {
                lblKetQua.Text =
                    "Kết quả: " + sv.MaSV + " - " + sv.HoTen +
                    " - " + sv.Lop + " - Điểm TB: " + sv.DiemTB;
            }
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaTim.Clear();
            lblKetQua.Text = "Kết quả: Chưa tìm kiếm";
            txtMaTim.Focus();
        }
    }
}