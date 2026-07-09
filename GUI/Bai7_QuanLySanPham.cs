using System;
using System.Drawing;
using System.Windows.Forms;
using _20233801_nguyenhangiang_lab11.BUS;
using _20233801_nguyenhangiang_lab11.Models;

namespace _20233801_nguyenhangiang_lab11.GUI
{
    public partial class Bai7_QuanLySanPham : Form
    {
        private Label lblTieuDe, lblMaSP, lblTenSP, lblDonGia, lblSoLuong, lblTongTien;
        private TextBox txtMaSP, txtTenSP, txtDonGia, txtSoLuong, txtTimKiem;
        private Button btnThem, btnXoa, btnTim, btnLamMoi, btnDong;
        private DataGridView dgvSanPham;

        private SanPhamBUS bus = new SanPhamBUS();

        public Bai7_QuanLySanPham()
        {
            TaoGiaoDien();
            DangKySuKien();
            HienThiDanhSach();
            HienThiTongTien();
        }

        private void TaoGiaoDien()
        {
            Text = "Bài 7 - Quản lý sản phẩm";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1120, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 7 - QUẢN LÝ SẢN PHẨM THEO MÔ HÌNH 3 LỚP";
            lblTieuDe.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            lblMaSP = TaoLabel("Mã SP:", 30, 90);
            txtMaSP = TaoTextBox(140, 86);

            lblTenSP = TaoLabel("Tên SP:", 30, 135);
            txtTenSP = TaoTextBox(140, 131);

            lblDonGia = TaoLabel("Đơn giá:", 30, 180);
            txtDonGia = TaoTextBox(140, 176);

            lblSoLuong = TaoLabel("Số lượng:", 30, 225);
            txtSoLuong = TaoTextBox(140, 221);

            btnThem = TaoButton("Thêm", 30, 285, 110);
            btnXoa = TaoButton("Xóa", 155, 285, 110);
            btnLamMoi = TaoButton("Làm mới", 30, 335, 110);
            btnDong = TaoButton("Đóng", 155, 335, 110);

            txtTimKiem = TaoTextBox(330, 86);
            txtTimKiem.PlaceholderText = "Nhập mã sản phẩm cần tìm";

            btnTim = TaoButton("Tìm kiếm", 580, 84, 120);

            lblTongTien = new Label();
            lblTongTien.Text = "Tổng tiền tồn kho: 0";
            lblTongTien.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTongTien.AutoSize = true;
            lblTongTien.Location = new Point(730, 90);

            dgvSanPham = new DataGridView();
            dgvSanPham.Location = new Point(330, 135);
            dgvSanPham.Size = new Size(740, 390);
            dgvSanPham.Font = new Font("Segoe UI", 10);
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.MultiSelect = false;
            dgvSanPham.ReadOnly = true;
            dgvSanPham.AllowUserToAddRows = false;

            Controls.Add(lblTieuDe);
            Controls.Add(lblMaSP);
            Controls.Add(txtMaSP);
            Controls.Add(lblTenSP);
            Controls.Add(txtTenSP);
            Controls.Add(lblDonGia);
            Controls.Add(txtDonGia);
            Controls.Add(lblSoLuong);
            Controls.Add(txtSoLuong);
            Controls.Add(btnThem);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(btnDong);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(lblTongTien);
            Controls.Add(dgvSanPham);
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
                Size = new Size(220, 28),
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
            btnXoa.Click += BtnXoa_Click;
            btnTim.Click += BtnTim_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnDong.Click += (s, e) => Close();

            dgvSanPham.CellClick += DgvSanPham_CellClick;
        }

        private void HienThiDanhSach()
        {
            dgvSanPham.DataSource = null;
            dgvSanPham.DataSource = bus.LayDanhSach();

            dgvSanPham.Columns["MaSP"].HeaderText = "Mã SP";
            dgvSanPham.Columns["TenSP"].HeaderText = "Tên SP";
            dgvSanPham.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvSanPham.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvSanPham.Columns["ThanhTien"].HeaderText = "Thành tiền";
        }

        private void HienThiTongTien()
        {
            lblTongTien.Text = "Tổng tiền tồn kho: " +
                bus.TinhTongTienTonKho().ToString("N0") + " VNĐ";
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (txtMaSP.Text.Trim() == "" ||
                txtTenSP.Text.Trim() == "" ||
                txtDonGia.Text.Trim() == "" ||
                txtSoLuong.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtDonGia.Text, out double donGia) || donGia <= 0)
            {
                MessageBox.Show("Đơn giá phải là số lớn hơn 0.",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0.",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SanPham sp = new SanPham(
                txtMaSP.Text.Trim(),
                txtTenSP.Text.Trim(),
                donGia,
                soLuong
            );

            bus.Them(sp);
            HienThiDanhSach();
            HienThiTongTien();
            LamMoiNhap();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string maSP = dgvSanPham.CurrentRow.Cells["MaSP"].Value.ToString();

            if (bus.XoaTheoMa(maSP))
            {
                HienThiDanhSach();
                HienThiTongTien();
                LamMoiNhap();
            }
        }

        private void BtnTim_Click(object sender, EventArgs e)
        {
            string maSP = txtTimKiem.Text.Trim();

            if (maSP == "")
            {
                MessageBox.Show("Vui lòng nhập mã sản phẩm cần tìm.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SanPham sp = bus.TimTheoMa(maSP);

            if (sp == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm.",
                    "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show(
                "Mã SP: " + sp.MaSP + "\n" +
                "Tên SP: " + sp.TenSP + "\n" +
                "Đơn giá: " + sp.DonGia.ToString("N0") + "\n" +
                "Số lượng: " + sp.SoLuong + "\n" +
                "Thành tiền: " + sp.ThanhTien.ToString("N0"),
                "Thông tin sản phẩm",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void DgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];

            txtMaSP.Text = row.Cells["MaSP"].Value.ToString();
            txtTenSP.Text = row.Cells["TenSP"].Value.ToString();
            txtDonGia.Text = row.Cells["DonGia"].Value.ToString();
            txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiNhap();
        }

        private void LamMoiNhap()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtDonGia.Clear();
            txtSoLuong.Clear();
            txtTimKiem.Clear();
            txtMaSP.Focus();
        }
    }
}