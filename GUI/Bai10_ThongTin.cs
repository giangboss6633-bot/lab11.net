using System.Drawing;
using System.Windows.Forms;

namespace _20233801_nguyenhangiang_lab11.GUI
{
    public partial class Bai10_ThongTin : Form
    {
        public Bai10_ThongTin()
        {
            Text = "Thông tin Mini Project";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(520, 300);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label lbl = new Label();
            lbl.Text =
                "MINI PROJECT - QUẢN LÝ KHÁCH HÀNG\n\n" +
                "Mô hình 3 lớp:\n" +
                "- GUI: giao diện nhập và hiển thị dữ liệu\n" +
                "- BUS: xử lý thêm, xóa, tìm kiếm khách hàng\n" +
                "- DAL: chuyển đổi và kiểm tra dữ liệu cơ bản\n\n" +
                "Chức năng: thêm, xóa, tìm kiếm và hiển thị danh sách khách hàng.";

            lbl.Font = new Font("Segoe UI", 10);
            lbl.AutoSize = false;
            lbl.Size = new Size(460, 200);
            lbl.Location = new Point(25, 25);

            Controls.Add(lbl);
        }
    }
}