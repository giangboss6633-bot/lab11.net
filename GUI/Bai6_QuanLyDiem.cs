using System;
using System.Drawing;
using System.Windows.Forms;
using _20233801_nguyenhangiang_lab11.BUS;

namespace _20233801_nguyenhangiang_lab11.GUI
{
    public partial class Bai6_QuanLyDiem : Form
    {
        private Label lblTieuDe, lblMaSV, lblHoTen, lblCC, lblGK, lblCK;
        private TextBox txtMaSV, txtHoTen, txtCC, txtGK, txtCK;
        private Button btnThem, btnLamMoi, btnDong;
        private DataGridView dgvDiem;

        private DiemBUS bus = new DiemBUS();

        public Bai6_QuanLyDiem()
        {
            TaoGiaoDien();
            DangKySuKien();
            TaoDuLieuMau();
            HienThiDanhSach();
        }

        private void TaoGiaoDien()
        {
            Text = "Bài 6 - Quản lý điểm sinh viên";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1050, 580);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblTieuDe = new Label();
            lblTieuDe.Text = "BÀI 6 - QUẢN LÝ ĐIỂM SINH VIÊN THEO MÔ HÌNH 3 LỚP";
            lblTieuDe.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(30, 25);

            lblMaSV = TaoLabel("Mã SV:", 30, 90);
            txtMaSV = TaoTextBox(150, 86);

            lblHoTen = TaoLabel("Họ tên:", 30, 135);
            txtHoTen = TaoTextBox(150, 131);

            lblCC = TaoLabel("Chuyên cần:", 30, 180);
            txtCC = TaoTextBox(150, 176);

            lblGK = TaoLabel("Giữa kỳ:", 30, 225);
            txtGK = TaoTextBox(150, 221);

            lblCK = TaoLabel("Cuối kỳ:", 30, 270);
            txtCK = TaoTextBox(150, 266);

            btnThem = TaoButton("Thêm điểm", 30, 330);
            btnLamMoi = TaoButton("Làm mới", 170, 330);
            btnDong = TaoButton("Đóng", 100, 385);

            dgvDiem = new DataGridView();
            dgvDiem.Location = new Point(330, 90);
            dgvDiem.Size = new Size(680, 380);
            dgvDiem.Font = new Font("Segoe UI", 10);
            dgvDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDiem.MultiSelect = false;
            dgvDiem.ReadOnly = true;
            dgvDiem.AllowUserToAddRows = false;

            Controls.Add(lblTieuDe);
            Controls.Add(lblMaSV);
            Controls.Add(txtMaSV);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblCC);
            Controls.Add(txtCC);
            Controls.Add(lblGK);
            Controls.Add(txtGK);
            Controls.Add(lblCK);
            Controls.Add(txtCK);
            Controls.Add(btnThem);
            Controls.Add(btnLamMoi);
            Controls.Add(btnDong);
            Controls.Add(dgvDiem);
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
                Size = new Size(150, 28),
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
            btnThem.Click += BtnThem_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
            btnDong.Click += (s, e) => Close();
        }

        private void TaoDuLieuMau()
        {
            bus.Them("SV01", "Nguyễn Văn A", 8, 7, 8);
            bus.Them("SV02", "Trần Thị B", 6, 5, 4);
            bus.Them("SV03", "Lê Văn C", 9, 8, 9);
        }

        private void HienThiDanhSach()
        {
            dgvDiem.DataSource = null;
            dgvDiem.DataSource = bus.LayDanhSach();

            dgvDiem.Columns["MaSV"].HeaderText = "Mã SV";
            dgvDiem.Columns["HoTen"].HeaderText = "Họ tên";
            dgvDiem.Columns["DiemCC"].HeaderText = "Chuyên cần";
            dgvDiem.Columns["DiemGK"].HeaderText = "Giữa kỳ";
            dgvDiem.Columns["DiemCK"].HeaderText = "Cuối kỳ";
            dgvDiem.Columns["DiemTongKet"].HeaderText = "Tổng kết";
            dgvDiem.Columns["XepLoai"].HeaderText = "Xếp loại";
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (txtMaSV.Text.Trim() == "" ||
                txtHoTen.Text.Trim() == "" ||
                txtCC.Text.Trim() == "" ||
                txtGK.Text.Trim() == "" ||
                txtCK.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraDiem(txtCC.Text, out double cc) ||
                !KiemTraDiem(txtGK.Text, out double gk) ||
                !KiemTraDiem(txtCK.Text, out double ck))
            {
                MessageBox.Show("Điểm phải là số từ 0 đến 10.",
                    "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bus.Them(
                txtMaSV.Text.Trim(),
                txtHoTen.Text.Trim(),
                cc,
                gk,
                ck
            );

            HienThiDanhSach();
            LamMoiNhap();
        }

        private bool KiemTraDiem(string text, out double diem)
        {
            return double.TryParse(text, out diem) && diem >= 0 && diem <= 10;
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiNhap();
        }

        private void LamMoiNhap()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtCC.Clear();
            txtGK.Clear();
            txtCK.Clear();
            txtMaSV.Focus();
        }
    }
}