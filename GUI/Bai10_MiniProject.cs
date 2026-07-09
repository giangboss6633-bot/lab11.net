using System;
using System.Drawing;
using System.Windows.Forms;
using _20233801_nguyenhangiang_lab11.BUS;
using _20233801_nguyenhangiang_lab11.Models;

namespace _20233801_nguyenhangiang_lab11.GUI
{
    public partial class Bai10_MiniProject : Form
    {
        private Label lblTieuDe, lblMaKH, lblHoTen, lblSDT, lblDiaChi;
        private TextBox txtMaKH, txtHoTen, txtSDT, txtDiaChi, txtTimKiem;
        private Button btnThem, btnXoa, btnTim, btnThongTin, btnLamMoi, btnDong;
        private DataGridView dgvKhachHang;

        private KhachHangBUS bus = new KhachHangBUS();

        public Bai10_MiniProject()
        {
            TaoGiaoDien();
            DangKySuKien();
            HienThiDanhSach();
        }

        private void TaoGiaoDien()
        {
            Text = "Bài 10 - Mini Project Quản lý khách hàng";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1120, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 10 - MINI PROJECT QUẢN LÝ KHÁCH HÀNG";
            lblTieuDe.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            lblMaKH = TaoLabel("Mã KH:", 30, 90);
            txtMaKH = TaoTextBox(140, 86);

            lblHoTen = TaoLabel("Họ tên:", 30, 135);
            txtHoTen = TaoTextBox(140, 131);

            lblSDT = TaoLabel("SĐT:", 30, 180);
            txtSDT = TaoTextBox(140, 176);

            lblDiaChi = TaoLabel("Địa chỉ:", 30, 225);
            txtDiaChi = TaoTextBox(140, 221);

            btnThem = TaoButton("Thêm", 30, 285, 110);
            btnXoa = TaoButton("Xóa", 155, 285, 110);
            btnLamMoi = TaoButton("Làm mới", 30, 335, 110);
            btnThongTin = TaoButton("Thông tin", 155, 335, 110);
            btnDong = TaoButton("Đóng", 92, 385, 110);

            txtTimKiem = TaoTextBox(330, 86);
            txtTimKiem.PlaceholderText = "Nhập mã KH cần tìm";

            btnTim = TaoButton("Tìm kiếm", 580, 84, 120);

            dgvKhachHang = new DataGridView();
            dgvKhachHang.Location = new Point(330, 135);
            dgvKhachHang.Size = new Size(740, 390);
            dgvKhachHang.Font = new Font("Segoe UI", 10);
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.MultiSelect = false;
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.AllowUserToAddRows = false;

            Controls.Add(lblTieuDe);
            Controls.Add(lblMaKH);
            Controls.Add(txtMaKH);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblSDT);
            Controls.Add(txtSDT);
            Controls.Add(lblDiaChi);
            Controls.Add(txtDiaChi);
            Controls.Add(btnThem);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(btnThongTin);
            Controls.Add(btnDong);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(dgvKhachHang);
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
            btnThongTin.Click += (s, e) => new Bai10_ThongTin().ShowDialog();
            btnDong.Click += (s, e) => Close();

            dgvKhachHang.CellClick += DgvKhachHang_CellClick;
        }

        private void HienThiDanhSach()
        {
            dgvKhachHang.DataSource = null;
            dgvKhachHang.DataSource = bus.LayDanhSach();

            dgvKhachHang.Columns["MaKH"].HeaderText = "Mã KH";
            dgvKhachHang.Columns["HoTen"].HeaderText = "Họ tên";
            dgvKhachHang.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
            dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa chỉ";
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text.Trim() == "" ||
                txtHoTen.Text.Trim() == "" ||
                txtSDT.Text.Trim() == "" ||
                txtDiaChi.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (bus.TimTheoMa(txtMaKH.Text.Trim()) != null)
            {
                MessageBox.Show("Mã khách hàng đã tồn tại.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            KhachHang kh = new KhachHang(
                txtMaKH.Text.Trim(),
                txtHoTen.Text.Trim(),
                txtSDT.Text.Trim(),
                txtDiaChi.Text.Trim()
            );

            bus.Them(kh);
            HienThiDanhSach();
            LamMoiNhap();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaKH.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập mã khách hàng cần xóa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!bus.XoaTheoMa(txtMaKH.Text.Trim()))
            {
                MessageBox.Show("Không tìm thấy khách hàng cần xóa.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            HienThiDanhSach();
            LamMoiNhap();
        }

        private void BtnTim_Click(object sender, EventArgs e)
        {
            string maKH = txtTimKiem.Text.Trim();

            if (maKH == "")
            {
                MessageBox.Show("Vui lòng nhập mã khách hàng cần tìm.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            KhachHang kh = bus.TimTheoMa(maKH);

            if (kh == null)
            {
                MessageBox.Show("Không tìm thấy khách hàng.",
                    "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show(
                "Mã KH: " + kh.MaKH + "\n" +
                "Họ tên: " + kh.HoTen + "\n" +
                "SĐT: " + kh.SoDienThoai + "\n" +
                "Địa chỉ: " + kh.DiaChi,
                "Thông tin khách hàng",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void DgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];

            txtMaKH.Text = row.Cells["MaKH"].Value.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
            txtSDT.Text = row.Cells["SoDienThoai"].Value.ToString();
            txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiNhap();
        }

        private void LamMoiNhap()
        {
            txtMaKH.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtTimKiem.Clear();
            txtMaKH.Focus();
        }
    }
}