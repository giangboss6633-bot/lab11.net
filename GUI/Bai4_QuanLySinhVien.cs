using System;
using System.Drawing;
using System.Windows.Forms;
using _20233801_nguyenhangiang_lab11.BUS;
using _20233801_nguyenhangiang_lab11.Models;

namespace _20233801_nguyenhangiang_lab11.GUI
{
    public partial class Bai4_QuanLySinhVien : Form
    {
        private Label lblTieuDe, lblMaSV, lblHoTen, lblLop, lblDiemTB;
        private TextBox txtMaSV, txtHoTen, txtLop, txtDiemTB;
        private Button btnThem, btnLamMoi, btnDong;
        private DataGridView dgvSinhVien;

        private SinhVienBUS bus = new SinhVienBUS();

        public Bai4_QuanLySinhVien()
        {
            TaoGiaoDien();
            DangKySuKien();
            HienThiDanhSach();
        }

        private void TaoGiaoDien()
        {
            Text = "Bài 4 - Quản lý sinh viên";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(950, 560);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 4 - QUẢN LÝ DANH SÁCH SINH VIÊN THEO 3 LỚP";
            lblTieuDe.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            lblMaSV = TaoLabel("Mã SV:", 30, 90);
            txtMaSV = TaoTextBox(130, 86);

            lblHoTen = TaoLabel("Họ tên:", 30, 135);
            txtHoTen = TaoTextBox(130, 131);

            lblLop = TaoLabel("Lớp:", 30, 180);
            txtLop = TaoTextBox(130, 176);

            lblDiemTB = TaoLabel("Điểm TB:", 30, 225);
            txtDiemTB = TaoTextBox(130, 221);

            btnThem = TaoButton("Thêm", 30, 285);
            btnLamMoi = TaoButton("Làm mới", 160, 285);
            btnDong = TaoButton("Đóng", 95, 340);

            dgvSinhVien = new DataGridView();
            dgvSinhVien.Location = new Point(340, 90);
            dgvSinhVien.Size = new Size(560, 360);
            dgvSinhVien.Font = new Font("Segoe UI", 10);
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;

            Controls.Add(lblTieuDe);
            Controls.Add(lblMaSV);
            Controls.Add(txtMaSV);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblLop);
            Controls.Add(txtLop);
            Controls.Add(lblDiemTB);
            Controls.Add(txtDiemTB);
            Controls.Add(btnThem);
            Controls.Add(btnLamMoi);
            Controls.Add(btnDong);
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
                Size = new Size(110, 38),
                Location = new Point(x, y)
            };
        }

        private void DangKySuKien()
        {
            btnThem.Click += BtnThem_Click;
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

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (txtMaSV.Text.Trim() == "" ||
                txtHoTen.Text.Trim() == "" ||
                txtLop.Text.Trim() == "" ||
                txtDiemTB.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sinh viên.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtDiemTB.Text, out double diemTB) || diemTB < 0 || diemTB > 10)
            {
                MessageBox.Show("Điểm trung bình phải là số từ 0 đến 10.",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SinhVien sv = new SinhVien(
                txtMaSV.Text.Trim(),
                txtHoTen.Text.Trim(),
                txtLop.Text.Trim(),
                diemTB
            );

            bus.Them(sv);
            HienThiDanhSach();
            LamMoiNhap();
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiNhap();
        }

        private void LamMoiNhap()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtLop.Clear();
            txtDiemTB.Clear();
            txtMaSV.Focus();
        }
    }
}