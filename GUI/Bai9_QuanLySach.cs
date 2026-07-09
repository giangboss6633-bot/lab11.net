using System;
using System.Drawing;
using System.Windows.Forms;
using _20233801_nguyenhangiang_lab11.BUS;
using _20233801_nguyenhangiang_lab11.Models;

namespace _20233801_nguyenhangiang_lab11.GUI
{
    public partial class Bai9_QuanLySach : Form
    {
        private Label lblTieuDe, lblMaSach, lblTenSach, lblTacGia, lblNamXB, lblSoLuong;
        private TextBox txtMaSach, txtTenSach, txtTacGia, txtNamXB, txtSoLuong;
        private Button btnThem, btnSua, btnXoa, btnLamMoi, btnDong;
        private DataGridView dgvSach;

        private SachBUS bus = new SachBUS();

        public Bai9_QuanLySach()
        {
            TaoGiaoDien();
            DangKySuKien();
            HienThiDanhSach();
        }

        private void TaoGiaoDien()
        {
            Text = "Bài 9 - Quản lý sách";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1120, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 9 - QUẢN LÝ SÁCH THEO MÔ HÌNH 3 LỚP";
            lblTieuDe.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            lblMaSach = TaoLabel("Mã sách:", 30, 90);
            txtMaSach = TaoTextBox(140, 86);

            lblTenSach = TaoLabel("Tên sách:", 30, 135);
            txtTenSach = TaoTextBox(140, 131);

            lblTacGia = TaoLabel("Tác giả:", 30, 180);
            txtTacGia = TaoTextBox(140, 176);

            lblNamXB = TaoLabel("Năm XB:", 30, 225);
            txtNamXB = TaoTextBox(140, 221);

            lblSoLuong = TaoLabel("Số lượng:", 30, 270);
            txtSoLuong = TaoTextBox(140, 266);

            btnThem = TaoButton("Thêm", 30, 330, 110);
            btnSua = TaoButton("Sửa", 155, 330, 110);
            btnXoa = TaoButton("Xóa", 30, 380, 110);
            btnLamMoi = TaoButton("Làm mới", 155, 380, 110);
            btnDong = TaoButton("Đóng", 92, 430, 110);

            dgvSach = new DataGridView();
            dgvSach.Location = new Point(330, 90);
            dgvSach.Size = new Size(740, 430);
            dgvSach.Font = new Font("Segoe UI", 10);
            dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSach.MultiSelect = false;
            dgvSach.ReadOnly = true;
            dgvSach.AllowUserToAddRows = false;

            Controls.Add(lblTieuDe);
            Controls.Add(lblMaSach);
            Controls.Add(txtMaSach);
            Controls.Add(lblTenSach);
            Controls.Add(txtTenSach);
            Controls.Add(lblTacGia);
            Controls.Add(txtTacGia);
            Controls.Add(lblNamXB);
            Controls.Add(txtNamXB);
            Controls.Add(lblSoLuong);
            Controls.Add(txtSoLuong);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(btnDong);
            Controls.Add(dgvSach);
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
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnDong.Click += (s, e) => Close();

            dgvSach.CellClick += DgvSach_CellClick;
        }

        private void HienThiDanhSach()
        {
            dgvSach.DataSource = null;
            dgvSach.DataSource = bus.LayDanhSach();

            dgvSach.Columns["MaSach"].HeaderText = "Mã sách";
            dgvSach.Columns["TenSach"].HeaderText = "Tên sách";
            dgvSach.Columns["TacGia"].HeaderText = "Tác giả";
            dgvSach.Columns["NamXuatBan"].HeaderText = "Năm XB";
            dgvSach.Columns["SoLuong"].HeaderText = "Số lượng";
        }

        private bool DocDuLieuNhap(out Sach sach)
        {
            sach = null;

            if (txtMaSach.Text.Trim() == "" ||
                txtTenSach.Text.Trim() == "" ||
                txtTacGia.Text.Trim() == "" ||
                txtNamXB.Text.Trim() == "" ||
                txtSoLuong.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sách.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtNamXB.Text, out int namXB))
            {
                MessageBox.Show("Năm xuất bản phải là số nguyên.",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!bus.KiemTraNamXuatBan(namXB))
            {
                MessageBox.Show("Năm xuất bản phải từ 1900 đến năm hiện tại.",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong < 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên không âm.",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            sach = new Sach(
                txtMaSach.Text.Trim(),
                txtTenSach.Text.Trim(),
                txtTacGia.Text.Trim(),
                namXB,
                soLuong
            );

            return true;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (!DocDuLieuNhap(out Sach sach))
                return;

            if (bus.TimTheoMa(sach.MaSach) != null)
            {
                MessageBox.Show("Mã sách đã tồn tại.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bus.Them(sach);
            HienThiDanhSach();
            LamMoiNhap();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (!DocDuLieuNhap(out Sach sach))
                return;

            if (!bus.Sua(sach))
            {
                MessageBox.Show("Không tìm thấy sách cần sửa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            HienThiDanhSach();
            LamMoiNhap();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaSach.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập mã sách cần xóa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!bus.XoaTheoMa(txtMaSach.Text.Trim()))
            {
                MessageBox.Show("Không tìm thấy sách cần xóa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            HienThiDanhSach();
            LamMoiNhap();
        }

        private void DgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSach.Rows[e.RowIndex];

            txtMaSach.Text = row.Cells["MaSach"].Value.ToString();
            txtTenSach.Text = row.Cells["TenSach"].Value.ToString();
            txtTacGia.Text = row.Cells["TacGia"].Value.ToString();
            txtNamXB.Text = row.Cells["NamXuatBan"].Value.ToString();
            txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiNhap();
        }

        private void LamMoiNhap()
        {
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtTacGia.Clear();
            txtNamXB.Clear();
            txtSoLuong.Clear();
            txtMaSach.Focus();
        }
    }
}