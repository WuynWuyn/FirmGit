using QLRapChieuPhim.BLL;
using QLRapChieuPhim.DAL.Data;
using QLRapChieuPhim.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLRapChieuPhim
{

    public partial class FrmPhim : Form
    {
        int maPhimDangChon = 0;
        private PhimService phimService = new PhimService();
        private SuatChieuService lichChieuService = new SuatChieuService();
        public FrmPhim()
        {
            InitializeComponent();

        }
        void LoadDanhSachPhim(string tuKhoa = "")
        {
            string theLoai = (cboTheLoai.SelectedItem != null && cboTheLoai.SelectedItem.ToString() != "Tất cả")
                     ? cboTheLoai.SelectedItem.ToString()
                     : null;

            // Gọi Service để lấy danh sách phim
            var dsPhim = phimService.LayTatCaPhim(tuKhoa, theLoai);

            // Bind dữ liệu vào DataGridView
            dgvPhim.DataSource = dsPhim
                .Select(p => new
                {
                    p.MaPhim,
                    p.TenPhim,
                    p.TheLoai,
                    p.ThoiLuong,
                    p.MoTa,
                    p.NgayKhoiChieu,
                    p.NgayKetThuc
                }).ToList();
        }

        void LoadTheLoai()
        {
            using (var db = new CinemaDbContext())
            {
                var dsTheLoai = db.Phims
                    .Select(p => p.TheLoai)
                    .Distinct()
                    .ToList();

                dsTheLoai.Insert(0, "Tất cả");

                cboTheLoai.DataSource = dsTheLoai;
            }
        }
        private void FrmPhim_Load(object sender, EventArgs e)
        {
            LoadTheLoai();
            LoadDanhSachPhim();
            dgvPhim.AutoGenerateColumns = true;
            dgvPhim.DataSource = phimService.LayTatCaPhim();
        }
        bool ValidatePhim()
        {
            if (string.IsNullOrWhiteSpace(txtTenPhim.Text))
            {
                MessageBox.Show("Tên phim không được để trống");
                return false;
            }

            if (!int.TryParse(txtThoiLuong.Text, out int tl) || tl <= 0)
            {
                MessageBox.Show("Thời lượng không hợp lệ");
                return false;
            }

            if (dtpNgayKetThuc.Value < dtpNgayKhoiChieu.Value)
            {
                MessageBox.Show("Ngày kết thúc phải ≥ ngày khởi chiếu");
                return false;
            }

            return true;
        }

        private void dgvPhim_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvPhim_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void dgvPhim_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvPhim.Rows[e.RowIndex];
            maPhimDangChon = Convert.ToInt32(row.Cells["MaPhim"].Value);

            txtMaPhim.Text = row.Cells["MaPhim"].Value?.ToString();
            txtTenPhim.Text = row.Cells["TenPhim"].Value?.ToString();
            cboTheLoai.SelectedItem = row.Cells["TheLoai"].Value?.ToString();
            txtThoiLuong.Text = row.Cells["ThoiLuong"].Value.ToString();
            dtpNgayKhoiChieu.Value = Convert.ToDateTime(row.Cells["NgayKhoiChieu"].Value);

            if (row.Cells["NgayKetThuc"].Value == null)
                chkDangChieu.Checked = true;
            else
            {
                chkDangChieu.Checked = false;
                dtpNgayKetThuc.Value = Convert.ToDateTime(row.Cells["NgayKetThuc"].Value);
            }

            txtMoTa.Text = row.Cells["MoTa"].Value?.ToString();

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidatePhim()) return;

            Phim p = new Phim
            {
                TenPhim = txtTenPhim.Text,
                TheLoai = cboTheLoai.Text,
                ThoiLuong = int.Parse(txtThoiLuong.Text),
                NgayKhoiChieu = dtpNgayKhoiChieu.Value,
                NgayKetThuc = chkDangChieu.Checked ? (DateTime?)null : dtpNgayKetThuc.Value,
                MoTa = txtMoTa.Text
            };

            phimService.Add(p); // gọi Service
            MessageBox.Show("Thêm phim thành công!");
            LoadDanhSachPhim();
            LamMoiForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maPhimDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn phim cần sửa!");
                return;
            }

            using (var db = new CinemaDbContext())
            {
                var phim = db.Phims.Find(maPhimDangChon);

                if (phim == null)
                {
                    MessageBox.Show("Không tìm thấy phim!");
                    return;
                }

                phim.TenPhim = txtTenPhim.Text;
                phim.TheLoai = cboTheLoai.Text;
                phim.NgayKhoiChieu = dtpNgayKhoiChieu.Value;

                db.SaveChanges();
            }

            LoadDanhSachPhim();
            MessageBox.Show("Cập nhật phim thành công!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maPhimDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn phim cần xóa!");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa phim này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (kq == DialogResult.No) return;

            phimService.XoaPhim(maPhimDangChon); // gọi Service xóa
            LoadDanhSachPhim();
            maPhimDangChon = 0;
            MessageBox.Show("Xóa phim thành công!");
        }
        void LamMoiForm()
        {
            txtTenPhim.Text = "";
            txtTenPhim.Clear();
            cboTheLoai.SelectedIndex = -1;
            dtpNgayKhoiChieu.Value = DateTime.Now;
            maPhimDangChon = 0;
            dgvPhim.ClearSelection();
            chkDangChieu.Checked = true;
            dtpNgayKetThuc.Enabled = false;

        }
        

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenPhim.Text))
            {
                MessageBox.Show("Tên phim không được để trống!");
                return;
            }

            if (maPhimDangChon == 0)
            {
                // Thêm phim
                Phim p = new Phim
                {
                    TenPhim = txtTenPhim.Text,
                    TheLoai = cboTheLoai.Text,
                    ThoiLuong = int.Parse(txtThoiLuong.Text),
                    NgayKhoiChieu = dtpNgayKhoiChieu.Value,
                    NgayKetThuc = chkDangChieu.Checked ? (DateTime?)null : dtpNgayKetThuc.Value,
                    MoTa = txtMoTa.Text
                };

                phimService.Add(p);  // gọi Service thêm
            }
            else
            {
                // Sửa phim
                Phim p = new Phim
                {
                    MaPhim = maPhimDangChon,
                    TenPhim = txtTenPhim.Text,
                    TheLoai = cboTheLoai.Text,
                    ThoiLuong = int.Parse(txtThoiLuong.Text),
                    NgayKhoiChieu = dtpNgayKhoiChieu.Value,
                    NgayKetThuc = chkDangChieu.Checked ? (DateTime?)null : dtpNgayKetThuc.Value,
                    MoTa = txtMoTa.Text
                };

                phimService.Update(p); // gọi Service sửa
            }

            MessageBox.Show("Lưu thành công!");
            LoadDanhSachPhim();
            LamMoiForm();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadDanhSachPhim(txtTimKiem.Text.Trim());
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LoadDanhSachPhim(txtTimKiem.Text.Trim());
        }
        private void cboTheLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDanhSachPhim(txtTimKiem.Text.Trim());
            
        }

        private void chkDangChieu_CheckedChanged(object sender, EventArgs e)
        {
            dtpNgayKetThuc.Enabled = !chkDangChieu.Checked;
        }
    }
}
