using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Bai02
{
    public partial class Form1 : Form
    {
        private List<string> lichSu = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnPheTinh_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra nhập đủ 2 ô
            if (string.IsNullOrWhiteSpace(txtSo1.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ 2 số!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSo2.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ 2 số!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo2.Focus();
                return;
            }

            // 2. Kiểm tra định dạng số
            if (!double.TryParse(txtSo1.Text.Trim(), out double so1))
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo1.Focus();
                return;
            }

            if (!double.TryParse(txtSo2.Text.Trim(), out double so2))
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSo2.Focus();
                return;
            }

            // 3. Xác định nút phép tính vừa bấm qua sender
            Button btnDuocBam = (Button)sender;
            string kyHieu = btnDuocBam.Text;
            double ketQua = 0;

            switch (kyHieu)
            {
                case "+":
                    ketQua = so1 + so2;
                    break;
                case "-":
                    ketQua = so1 - so2;
                    break;
                case "×":
                    ketQua = so1 * so2;
                    break;
                case "÷":
                    if (so2 == 0)
                    {
                        MessageBox.Show("Không thể chia cho 0!", "Lỗi tính toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtSo2.Focus();
                        return;
                    }
                    ketQua = so1 / so2;
                    break;
                default:
                    return;
            }

            // 4. Hiển thị kết quả
            lblKetQua.Text = $"Kết quả: {so1} {kyHieu} {so2} = {ketQua}";

            // 5. Lưu lịch sử (mới nhất ở đầu danh sách)
            string dong = $"{so1} {kyHieu} {so2} = {ketQua}";
            lichSu.Insert(0, dong);
            lstLichSu.Items.Insert(0, dong);
        }
        private void btnXoaLichSu_Click(object sender, EventArgs e)
        {
            if (lichSu.Count == 0)
            {
                MessageBox.Show("Chưa có lịch sử để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ketQuaXacNhan = MessageBox.Show(
                "Bạn có chắc muốn xóa toàn bộ lịch sử tính toán?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (ketQuaXacNhan == DialogResult.Yes)
            {
                lichSu.Clear();
                lstLichSu.Items.Clear();
            }
        }
    }
}