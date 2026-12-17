using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Bai3
{
    public partial class Form1 : Form
    {
        private List<SinhVien> danhSachSV = new List<SinhVien>();
        private bool dangSua = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBoxKhoa();
            KhoiTaoDuLieuMau();
            CapNhatGiaoDienDanhSach();
            LamMoiForm();
        }

        private void KhoiTaoComboBoxKhoa()
        {
            cboKhoa.Items.Clear();
            cboKhoa.Items.Add("Công nghệ thông tin");
            cboKhoa.Items.Add("Quản trị kinh doanh");
            cboKhoa.Items.Add("Kỹ thuật Công trình");
            cboKhoa.Items.Add("Ngôn ngữ Anh");
            cboKhoa.Items.Add("Dược");
            cboKhoa.SelectedIndex = 0;
        }

        private void KhoiTaoDuLieuMau()
        {
            danhSachSV.Add(new SinhVien
            {
                MaSV = "SV001",
                HoTen = "Nguyễn Văn An",
                NgaySinh = new DateTime(2003, 5, 12),
                GioiTinh = "Nam",
                Khoa = "Công nghệ thông tin",
                DiemTB = 8.2
            });

            danhSachSV.Add(new SinhVien
            {
                MaSV = "SV002",
                HoTen = "Trần Thị Bích",
                NgaySinh = new DateTime(2003, 8, 20),
                GioiTinh = "Nữ",
                Khoa = "Quản trị kinh doanh",
                DiemTB = 7.5
            });

            danhSachSV.Add(new SinhVien
            {
                MaSV = "SV003",
                HoTen = "Lê Văn Cường",
                NgaySinh = new DateTime(2004, 1, 15),
                GioiTinh = "Nam",
                Khoa = "Kỹ thuật Công trình",
                DiemTB = null
            });
        }

        private void CapNhatGiaoDienDanhSach()
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();

            var ketQuaLoc = string.IsNullOrEmpty(tuKhoa)
                ? danhSachSV
                : danhSachSV.Where(sv =>
                    sv.MaSV.ToLower().Contains(tuKhoa) ||
                    sv.HoTen.ToLower().Contains(tuKhoa) ||
                    sv.Khoa.ToLower().Contains(tuKhoa)).ToList();

            var duLieuHienThi = ketQuaLoc.Select(sv => new
            {
                MaSV = sv.MaSV,
                HoTen = sv.HoTen,
                NgaySinh = sv.NgaySinh.ToString("dd/MM/yyyy"),
                GioiTinh = sv.GioiTinh,
                Khoa = sv.Khoa,
                DiemTB = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString("0.##") : "Chưa có"
            }).ToList();

            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = duLieuHienThi;

            if (dgvSinhVien.Columns.Count >= 6)
            {
                dgvSinhVien.Columns["MaSV"].HeaderText = "Mã SV";
                dgvSinhVien.Columns["HoTen"].HeaderText = "Họ và Tên";
                dgvSinhVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                dgvSinhVien.Columns["GioiTinh"].HeaderText = "Giới tính";
                dgvSinhVien.Columns["Khoa"].HeaderText = "Khoa";
                dgvSinhVien.Columns["DiemTB"].HeaderText = "Điểm TB";
            }

            lblTongSo.Text = $"Tổng số sinh viên: {danhSachSV.Count}";

            var thongKe = danhSachSV
                .GroupBy(sv => sv.Khoa)
                .Select(g => $"{g.Key}: {g.Count()}");
            lblThongKeKhoa.Text = "Theo khoa: " + string.Join(" | ", thongKe);
        }

        private bool KiemTraDuLieuNhap(bool kiemTraTrungMa, out double? diemTB)
        {
            diemTB = null;

            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrWhiteSpace(maSV))
            {
                MessageBox.Show("Vui lòng nhập Mã SV!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập Họ và tên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            if (kiemTraTrungMa && danhSachSV.Any(sv => sv.MaSV.Equals(maSV, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Mã SV đã tồn tại, vui lòng nhập mã khác!", "Trùng mã sinh viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }

            if (cboKhoa.SelectedItem == null || string.IsNullOrWhiteSpace(cboKhoa.Text))
            {
                MessageBox.Show("Vui lòng chọn Khoa!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhoa.Focus();
                return false;
            }

            string strDiem = txtDiemTB.Text.Trim();
            if (!string.IsNullOrEmpty(strDiem))
            {
                if (!double.TryParse(strDiem, out double diem) || diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm TB phải là số từ 0 đến 10!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return false;
                }
                diemTB = diem;
            }

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieuNhap(kiemTraTrungMa: true, out double? diemTB))
                return;

            var svMoi = new SinhVien
            {
                MaSV = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = rdoNu.Checked ? "Nữ" : "Nam",
                Khoa = cboKhoa.SelectedItem.ToString() ?? "",
                DiemTB = diemTB
            };

            danhSachSV.Add(svMoi);
            CapNhatGiaoDienDanhSach();
            LamMoiForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string maCanSua = txtMaSV.Text.Trim();
            var svCanSua = danhSachSV.FirstOrDefault(sv => sv.MaSV.Equals(maCanSua, StringComparison.OrdinalIgnoreCase));

            if (!dangSua || svCanSua == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraDuLieuNhap(kiemTraTrungMa: false, out double? diemTB))
                return;

            svCanSua.HoTen = txtHoTen.Text.Trim();
            svCanSua.NgaySinh = dtpNgaySinh.Value.Date;
            svCanSua.GioiTinh = rdoNu.Checked ? "Nữ" : "Nam";
            svCanSua.Khoa = cboKhoa.SelectedItem.ToString() ?? "";
            svCanSua.DiemTB = diemTB;

            CapNhatGiaoDienDanhSach();
            LamMoiForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null || dgvSinhVien.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maSV = dgvSinhVien.CurrentRow.Cells["MaSV"].Value?.ToString() ?? "";
            var svCanXoa = danhSachSV.FirstOrDefault(sv => sv.MaSV == maSV);
            if (svCanXoa == null)
                return;

            var xacNhan = MessageBox.Show(
                $"Bạn có chắc muốn xóa sinh viên \"{svCanXoa.HoTen}\" ({svCanXoa.MaSV})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan == DialogResult.Yes)
            {
                danhSachSV.Remove(svCanXoa);
                CapNhatGiaoDienDanhSach();
                LamMoiForm();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void LamMoiForm()
        {
            dangSua = false;
            txtMaSV.ReadOnly = false;
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0)
                cboKhoa.SelectedIndex = 0;
            dgvSinhVien.ClearSelection();
            txtMaSV.Focus();
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSinhVien.Rows.Count)
                return;

            string maSV = dgvSinhVien.Rows[e.RowIndex].Cells["MaSV"].Value?.ToString() ?? "";
            var sv = danhSachSV.FirstOrDefault(x => x.MaSV == maSV);
            if (sv == null)
                return;

            dangSua = true;
            txtMaSV.Text = sv.MaSV;
            txtMaSV.ReadOnly = true;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;

            if (sv.GioiTinh == "Nữ")
                rdoNu.Checked = true;
            else
                rdoNam.Checked = true;

            int indexKhoa = cboKhoa.Items.IndexOf(sv.Khoa);
            if (indexKhoa >= 0)
                cboKhoa.SelectedIndex = indexKhoa;

            txtDiemTB.Text = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString("0.##") : "";
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            CapNhatGiaoDienDanhSach();
        }
    }
}