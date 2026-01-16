using QLRapChieuPhim.BLL;
using QLRapChieuPhim.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QLRapChieuPhim
{
    public partial class FrmSuatChieu : Form
    {
        private SuatChieuService SuatChieuService = new SuatChieuService();
        private int maSuatDangChon = 0;
        private PhongService phongService = new PhongService();
        private PhimService phimService = new PhimService();
        
        public FrmSuatChieu()
        {
            InitializeComponent();
        }

        private void FrmSuatChieu_Load(object sender, EventArgs e)
        {
            cboPhim.DataSource = phimService.LayTatCaPhim();
            cboPhim.DisplayMember = "TenPhim";
            cboPhim.ValueMember = "MaPhim";
            cboPhim.SelectedIndex = -1;

            cboPhong.DataSource = phongService.LayTatCaPhong();
            cboPhong.DisplayMember = "TenPhong";
            cboPhong.ValueMember = "MaPhong";
            cboPhong.SelectedIndex = -1;

            LoadDanhSachSuatChieu();
        }

        

        void LoadDanhSachSuatChieu()
        {
            var ds = SuatChieuService.LayTatCaLichChieu();

            var data = ds.Select(s => new
            {
                s.MaSuat,
                MaPhim = s.MaPhim,
                MaPhong = s.MaPhong,
                TenPhim = s.Phim.TenPhim,
                TenPhong = s.PhongChieu.TenPhong,
                s.NgayChieu,
                s.GioBatDau,
                GioKetThuc = s.GioBatDau.Add(
                    TimeSpan.FromMinutes(s.Phim.ThoiLuong)),
                s.GiaVe
            }).ToList();

            dgvSuatChieu.DataSource = data;
        }

        private bool ValidateSuatChieu()
        {
            if (cboPhim.SelectedIndex == -1)
            {
                MessageBox.Show("Chọn phim");
                return false;
            }

            if (cboPhong.SelectedIndex == -1)
            {
                MessageBox.Show("Chọn phòng");
                return false;
            }

            if (!decimal.TryParse(txtGiaVe.Text, out decimal gia) || gia <= 0)
            {
                MessageBox.Show("Giá vé không hợp lệ");
                return false;
            }

            return true;
        }
        private void ResetForm()
        {
            cboPhim.SelectedIndex = -1;
            cboPhong.SelectedIndex = -1;
            txtGiaVe.Clear();
            dtpNgayChieu.Value = DateTime.Now;
            dtpGioBatDau.Value = DateTime.Now;
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboPhim.SelectedValue == null)
                    throw new Exception("Chưa chọn PHIM");

                if (cboPhong.SelectedValue == null)
                    throw new Exception("Chưa chọn PHÒNG");

                if (!decimal.TryParse(txtGiaVe.Text, out decimal giaVe))
                    throw new Exception("Giá vé không hợp lệ");

                SuatChieu sc = new SuatChieu
                {
                    MaPhim = Convert.ToInt32(cboPhim.SelectedValue),
                    MaPhong = Convert.ToInt32(cboPhong.SelectedValue),
                    NgayChieu = dtpNgayChieu.Value.Date,
                    GioBatDau = dtpGioBatDau.Value.TimeOfDay,
                    GiaVe = giaVe
                };

                SuatChieuService.ThemSuatChieu(sc);

                MessageBox.Show("✔ Thêm suất chiếu thành công");
                LoadDanhSachSuatChieu();
                ResetForm();
            }
            catch (Exception ex)
            {
                string loiThat =
                    ex.InnerException != null
                    ? ex.InnerException.Message
                    : ex.Message;

                MessageBox.Show(
                    "❌ LỖI THẬT:\n" + loiThat,
                    "DEBUG",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maSuatDangChon == 0)
            {
                MessageBox.Show("Chọn suất chiếu cần sửa!");
                return;
            }

            if (!ValidateSuatChieu()) return;

            SuatChieu sc = new SuatChieu
            {
                MaSuat = maSuatDangChon, // ⚠️ QUAN TRỌNG
                MaPhim = (int)cboPhim.SelectedValue,
                MaPhong = (int)cboPhong.SelectedValue,
                NgayChieu = dtpNgayChieu.Value.Date,
                GioBatDau = dtpGioBatDau.Value.TimeOfDay,
                GiaVe = decimal.Parse(txtGiaVe.Text)
            };

            SuatChieuService.SuaSuatChieu(sc);

            LoadDanhSachSuatChieu();
            MessageBox.Show("Cập nhật thành công!");
            ResetForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maSuatDangChon == 0)
            {
                MessageBox.Show("Chọn lịch chiếu cần xóa!");
                return;
            }

            if (MessageBox.Show("Xóa lịch chiếu này?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                SuatChieuService.XoaSuatChieu(maSuatDangChon);
                LoadDanhSachSuatChieu();
                LamMoiForm();
            }
        }

        void LamMoiForm()
        {
            maSuatDangChon = 0;
            cboPhim.SelectedIndex = -1;
            cboPhong.SelectedIndex = -1;
            dtpNgayChieu.Value = DateTime.Today;
            dtpGioBatDau.Value = DateTime.Now;
            dtpGioKetThuc.Value = DateTime.Now;
            txtGiaVe.Clear();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void dgvSuatChieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvSuatChieu.Rows[e.RowIndex];

            maSuatDangChon = (int)row.Cells["MaSuat"].Value;
            cboPhim.SelectedValue = row.Cells["MaPhim"].Value;
            cboPhong.SelectedValue = row.Cells["MaPhong"].Value;
            dtpNgayChieu.Value = (DateTime)row.Cells["NgayChieu"].Value;
            dtpGioBatDau.Value = DateTime.Today.Add(
                (TimeSpan)row.Cells["GioBatDau"].Value);
            txtGiaVe.Text = row.Cells["GiaVe"].Value.ToString();
        }

        private void dtpGioBatDau_ValueChanged(object sender, EventArgs e)
        {
            if (cboPhim.SelectedValue == null) return;

            var phim = phimService.LayTatCaPhim()
                        .FirstOrDefault(p => p.MaPhim == (int)cboPhim.SelectedValue);

            if (phim != null)
            {
                dtpGioKetThuc.Value =
                    dtpGioBatDau.Value.AddMinutes(phim.ThoiLuong);
            }
        }
    }
}
