using System;
using System.Drawing;
using System.Windows.Forms;
using _20233801_nguyenhangiang_lab11.BUS;
using _20233801_nguyenhangiang_lab11.Models;

namespace _20233801_nguyenhangiang_lab11.GUI
{
    public partial class Bai8_QuanLyNhanVien : Form
    {
        private Label lblTieuDe, lblMaNV, lblHoTen, lblPhongBan, lblHeSoLuong;
        private TextBox txtMaNV, txtHoTen, txtHeSoLuong;
        private ComboBox cboPhongBan, cboLocPhongBan;
        private Button btnThem, btnLoc, btnTatCa, btnLamMoi, btnDong;
        private DataGridView dgvNhanVien;

        private NhanVienBUS bus = new NhanVienBUS();

        public Bai8_QuanLyNhanVien()
        {
            TaoGiaoDien();
            DangKySuKien();
            HienThiDanhSach(bus.LayDanhSach());
        }

        private void TaoGiaoDien()
        {
            Text = "Bài 8 - Quản lý nhân viên";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1120, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 8 - QUẢN LÝ NHÂN VIÊN THEO MÔ HÌNH 3 LỚP";
            lblTieuDe.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            lblMaNV = TaoLabel("Mã NV:", 30, 90);
            txtMaNV = TaoTextBox(150, 86);

            lblHoTen = TaoLabel("Họ tên:", 30, 135);
            txtHoTen = TaoTextBox(150, 131);

            lblPhongBan = TaoLabel("Phòng ban:", 30, 180);

            cboPhongBan = TaoComboBox(150, 176);
            cboPhongBan.Items.Add("IT");
            cboPhongBan.Items.Add("Kế toán");
            cboPhongBan.Items.Add("Nhân sự");
            cboPhongBan.Items.Add("Kinh doanh");
            cboPhongBan.SelectedIndex = 0;

            lblHeSoLuong = TaoLabel("Hệ số lương:", 30, 225);
            txtHeSoLuong = TaoTextBox(150, 221);

            btnThem = TaoButton("Thêm", 30, 285, 110);
            btnLamMoi = TaoButton("Làm mới", 155, 285, 110);
            btnDong = TaoButton("Đóng", 92, 335, 110);

            cboLocPhongBan = TaoComboBox(330, 86);
            cboLocPhongBan.Items.Add("IT");
            cboLocPhongBan.Items.Add("Kế toán");
            cboLocPhongBan.Items.Add("Nhân sự");
            cboLocPhongBan.Items.Add("Kinh doanh");
            cboLocPhongBan.SelectedIndex = 0;

            btnLoc = TaoButton("Lọc phòng ban", 560, 84, 140);
            btnTatCa = TaoButton("Hiển thị tất cả", 720, 84, 140);

            dgvNhanVien = new DataGridView();
            dgvNhanVien.Location = new Point(330, 135);
            dgvNhanVien.Size = new Size(740, 390);
            dgvNhanVien.Font = new Font("Segoe UI", 10);
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.AllowUserToAddRows = false;

            Controls.Add(lblTieuDe);
            Controls.Add(lblMaNV);
            Controls.Add(txtMaNV);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblPhongBan);
            Controls.Add(cboPhongBan);
            Controls.Add(lblHeSoLuong);
            Controls.Add(txtHeSoLuong);
            Controls.Add(btnThem);
            Controls.Add(btnLamMoi);
            Controls.Add(btnDong);
            Controls.Add(cboLocPhongBan);
            Controls.Add(btnLoc);
            Controls.Add(btnTatCa);
            Controls.Add(dgvNhanVien);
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

        private ComboBox TaoComboBox(int x, int y)
        {
            return new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(170, 28),
                Location = new Point(x, y),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
        }

        private Button TaoButton(string text, int x, int y, int width)
        {
            return new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(width, 38),
                Location = new Point(x, y)
            };
        }

        private void DangKySuKien()
        {
            btnThem.Click += BtnThem_Click;
            btnLoc.Click += BtnLoc_Click;
            btnTatCa.Click += BtnTatCa_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnDong.Click += (s, e) => Close();
        }

        private void HienThiDanhSach(object danhSach)
        {
            dgvNhanVien.DataSource = null;
            dgvNhanVien.DataSource = danhSach;

            dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";
            dgvNhanVien.Columns["HoTen"].HeaderText = "Họ tên";
            dgvNhanVien.Columns["PhongBan"].HeaderText = "Phòng ban";
            dgvNhanVien.Columns["HeSoLuong"].HeaderText = "Hệ số lương";
            dgvNhanVien.Columns["Luong"].HeaderText = "Lương";
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text.Trim() == "" ||
                txtHoTen.Text.Trim() == "" ||
                txtHeSoLuong.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtHeSoLuong.Text, out double heSoLuong) || heSoLuong <= 0)
            {
                MessageBox.Show("Hệ số lương phải là số lớn hơn 0.",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            NhanVien nv = new NhanVien(
                txtMaNV.Text.Trim(),
                txtHoTen.Text.Trim(),
                cboPhongBan.Text,
                heSoLuong
            );

            bus.Them(nv);
            HienThiDanhSach(bus.LayDanhSach());
            LamMoiNhap();
        }

        private void BtnLoc_Click(object sender, EventArgs e)
        {
            HienThiDanhSach(bus.TimTheoPhongBan(cboLocPhongBan.Text));
        }

        private void BtnTatCa_Click(object sender, EventArgs e)
        {
            HienThiDanhSach(bus.LayDanhSach());
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiNhap();
        }

        private void LamMoiNhap()
        {
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtHeSoLuong.Clear();
            cboPhongBan.SelectedIndex = 0;
            txtMaNV.Focus();
        }
    }
}