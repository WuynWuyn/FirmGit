using QLRapChieuPhim.BLL;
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
    public partial class FrmPhongChieu : Form
    {
        private readonly PhongService phongService = new PhongService();
        int maPhongDangChon = 0;
        public FrmPhongChieu()
        {
            InitializeComponent();
        }

        private void FrmPhongChieu_Load(object sender, EventArgs e)
        {
            cboLoaiPhong.Items.AddRange(new string[] { "Thường", "VIP", "IMAX" });
            cboLoaiPhong.SelectedIndex = 0;

            LoadPhongChieu();
        }
        private void LoadPhongChieu()
        {
            using (var db = new CinemaDbContext())
            {
                var data = db.PhongChieux
                    .Include(p => p.Ghes)   // ⭐ QUAN TRỌNG
                    .Select(p => new
                    {
                        p.MaPhong,
                        p.TenPhong,
                        SoGhe = p.Ghes.Count
                    })
                    .ToList();

                dgvPhongChieu.DataSource = data;
            }
        }

        private void ResetForm()
        {
            maPhongDangChon = 0;
            txtMaPhong.Text = "";
            txtTenPhong.Text = "";
            txtSoGhe.Text = "";
        }

        private void dgvPhongChieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvPhongChieu.Rows[e.RowIndex];
            maPhongDangChon = Convert.ToInt32(row.Cells["MaPhong"].Value);

            txtMaPhong.Text = maPhongDangChon.ToString();
            txtTenPhong.Text = row.Cells["TenPhong"].Value.ToString();
            txtSoGhe.Text = row.Cells["SoGhe"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            int soGhe = int.Parse(txtSoGhe.Text);

            var phong = new PhongChieu
            {
                TenPhong = txtTenPhong.Text
            };

            phongService.ThemPhong(phong);

            LoadPhongChieu();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maPhongDangChon == 0) return;

            int soGheMoi = int.Parse(txtSoGhe.Text);

            using (var db = new CinemaDbContext())
            {
                var p = db.PhongChieux
                          .Include(x => x.Ghes)
                          .FirstOrDefault(x => x.MaPhong == maPhongDangChon);

                if (p == null) return;

                // 1️⃣ Sửa thông tin phòng
                p.TenPhong = txtTenPhong.Text.Trim();
                p.LoaiPhong = cboLoaiPhong.Text;

                // 2️⃣ XỬ LÝ GHẾ
                int soGheCu = p.Ghes.Count;

                if (soGheMoi > soGheCu)
                {
                    // ➕ THÊM GHẾ
                    for (int i = soGheCu + 1; i <= soGheMoi; i++)
                    {
                        p.Ghes.Add(new Ghe
                        {
                            TenGhe = "G" + i,
                            MaPhong = p.MaPhong
                        });
                    }
                }
                else if (soGheMoi < soGheCu)
                {
                    // ➖ XOÁ GHẾ CUỐI
                    var gheCanXoa = p.Ghes
                                     .OrderByDescending(g => g.MaGhe)
                                     .Take(soGheCu - soGheMoi)
                                     .ToList();

                    db.Ghes.RemoveRange(gheCanXoa);
                }

                db.SaveChanges();
            }

            LoadPhongChieu();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maPhongDangChon == 0) return;

            phongService.XoaPhong(maPhongDangChon);
            LoadPhongChieu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
