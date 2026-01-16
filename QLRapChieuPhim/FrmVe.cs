using QLRapChieuPhim.BUS;
using QLRapChieuPhim.DAL.Data;
using QLRapChieuPhim.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace QLRapChieuPhim
{
    
    public partial class FrmVe : Form
    {
        private VeService veService = new VeService();
        public FrmVe()
        {
            InitializeComponent();
        }

        private void FrmVe_Load(object sender, EventArgs e)
        {
            LoadPhim();

            cboThanhToan.Items.Add("Tiền mặt");
            cboThanhToan.Items.Add("Online");
            cboThanhToan.SelectedIndex = 0;

            KhoiTaoDgvGhe();
        }
        private void LoadSuatChieu()
        {
            using (var db = new CinemaDbContext())
            {
                var list = db.SuatChieus
                             .Include(sc => sc.Phim)
                             .Include(sc => sc.PhongChieu)
                             .Where(sc => sc.NgayChieu >= DateTime.Today)
                             .ToList();

                cboSuatChieu.DataSource = list;

                cboSuatChieu.DisplayMember = "HienThi"; // đổi ở dưới
                cboSuatChieu.ValueMember = "MaSuat";
                cboSuatChieu.SelectedIndex = -1;
            }
        }
        private void LoadPhim()
        {
            using (var db = new CinemaDbContext())
            {
                var dsPhim = db.Phims.ToList();

                cboPhim.DataSource = dsPhim;
                cboPhim.DisplayMember = "TenPhim";
                cboPhim.ValueMember = "MaPhim";
                cboPhim.SelectedIndex = -1;
            }
        }
        private void KhoiTaoDgvGhe()
        {
            dgvGhe.Columns.Clear();
            dgvGhe.AllowUserToAddRows = false;
            dgvGhe.AutoGenerateColumns = false;

            dgvGhe.Columns.Add("TenGhe", "Ghế");
            dgvGhe.Columns.Add("TrangThai", "Trạng thái");

            DataGridViewTextBoxColumn colMaGhe = new DataGridViewTextBoxColumn();
            colMaGhe.Name = "MaGhe";
            colMaGhe.Visible = false;
            dgvGhe.Columns.Add(colMaGhe);

            DataGridViewCheckBoxColumn chon = new DataGridViewCheckBoxColumn();
            chon.Name = "Chon";
            chon.HeaderText = "Chọn";
            dgvGhe.Columns.Add(chon);
        }
        private void cboSuatChieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSuatChieu.SelectedValue == null) return;

            int maSuat = (int)cboSuatChieu.SelectedValue;

            using (var db = new CinemaDbContext())
            {
                var sc = db.SuatChieus
                           .Include(x => x.PhongChieu)
                           .FirstOrDefault(x => x.MaSuat == maSuat);

                if (sc == null) return;

                // 👉 GIÁ VÉ
                txtGiaVe.Text = sc.GiaVe.ToString("N0");

                // 👉 PHÒNG (txt hay cbo đều được)
                txtPhong.Text = sc.PhongChieu.TenPhong;

                // 👉 GHẾ
                LoadGhe(sc.MaSuat, sc.MaPhong);
            }
        }
        private void LoadGhe(int maSuat, int maPhong)
        {
            using (var db = new CinemaDbContext())
            {
                var dsGhe = db.Ghes
                    .Where(g => g.MaPhong == maPhong)
                    .Select(g => new
                    {
                        g.MaGhe,
                        g.TenGhe,
                        DaBan = db.Ves.Any(v => v.MaSuat == maSuat && v.MaGhe == g.MaGhe)
                    })
                    .ToList();

                dgvGhe.Rows.Clear();

                foreach (var ghe in dsGhe)
                {
                    dgvGhe.Rows.Add(
                        ghe.TenGhe,
                        ghe.DaBan ? "Đã bán" : "Trống",
                        ghe.DaBan,
                        false
                    );
                }
            }
        }

        private void dgvGhe_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvGhe.Columns["Chon"].Index)
                TinhTongTien();
        }

        private void dgvGhe_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvGhe.IsCurrentCellDirty)
                dgvGhe.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
        private void TinhTongTien()
        {
            if (string.IsNullOrEmpty(txtGiaVe.Text)) return;

            decimal giaVe = decimal.Parse(txtGiaVe.Text.Replace(",", ""));
            int soGhe = 0;

            foreach (DataGridViewRow row in dgvGhe.Rows)
            {
                if (Convert.ToBoolean(row.Cells["Chon"].Value) == true)
                    soGhe++;
            }

            txtTien.Text = (soGhe * giaVe).ToString("N0");
        }

        private void btnBanVe_Click(object sender, EventArgs e)
        {
            if (!chkdaban.Checked)
            {
                MessageBox.Show("❌ Vé chưa được thanh toán, không thể bán!",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2️⃣ Kiểm tra suất chiếu
            if (cboSuatChieu.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn suất chiếu!");
                return;
            }

            // 3️⃣ Lấy ghế đã chọn
            var gheDuocChon = dgvGhe.Rows
                .Cast<DataGridViewRow>()
                .Where(r => r.Cells["Chon"].Value != null && (bool)r.Cells["Chon"].Value)
                .ToList();

            if (gheDuocChon.Count == 0)
            {
                MessageBox.Show("Chưa chọn ghế!");
                return;
            }

            var sc = cboSuatChieu.SelectedItem as SuatChieu;

            using (var db = new CinemaDbContext())
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    foreach (var row in gheDuocChon)
                    {
                        int maGhe = Convert.ToInt32(row.Cells["MaGhe"].Value);

                        Ve ve = new Ve
                        {
                            MaSuat = sc.MaSuat,
                            MaGhe = maGhe,
                            GiaVeThucTe = sc.GiaVe,
                            PhuongThucThanhToan = cboThanhToan.Text,
                            TrangThai = "DaThanhToan",
                            NgayBan = DateTime.Now
                        };

                        db.Ves.Add(ve);
                    }

                    db.SaveChanges();
                    tran.Commit();

                    MessageBox.Show("🎉 Bán vé thành công!");

                    LoadGhe(sc.MaSuat, sc.MaPhong);
                    txtTien.Text = "0";
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("❌ Lỗi bán vé: " + ex.Message);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cboPhim.SelectedIndex = -1;
            cboSuatChieu.SelectedIndex = -1;

            txtGiaVe.Clear();
            txtTien.Clear();

            dgvGhe.Rows.Clear();

            cboThanhToan.SelectedIndex = 0;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhim.SelectedItem == null) return;
            if (!(cboPhim.SelectedItem is Phim)) return;

            Phim phim = (Phim)cboPhim.SelectedItem;
            int maPhim = phim.MaPhim;

            using (var db = new CinemaDbContext())
            {
                var dsSuat = db.SuatChieus
                    .Include(sc => sc.PhongChieu)
                    .Where(sc => sc.MaPhim == maPhim
                              && sc.NgayChieu >= DateTime.Today)
                    .ToList();

                cboSuatChieu.DataSource = dsSuat;
                cboSuatChieu.DisplayMember = "MaSuat";
                cboSuatChieu.ValueMember = "MaSuat";
                cboSuatChieu.SelectedIndex = -1;
            }
        }

        private void chbdaban_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdaban.Checked)
                chkchuaban.Checked = false;
        }

        private void chbchuaban_CheckedChanged(object sender, EventArgs e)
        {
            if (chkchuaban.Checked)
                chkdaban.Checked = false;
        }

        private void dgvGhe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvGhe.Columns["Chon"].Index)
            {
                bool daBan = dgvGhe.Rows[e.RowIndex]
                    .Cells["TrangThai"].Value.ToString() == "Đã bán";

                if (daBan)
                {
                    dgvGhe.Rows[e.RowIndex].Cells["Chon"].Value = false;
                    MessageBox.Show("Ghế đã bán!");
                }
            }
        }
    }
}
