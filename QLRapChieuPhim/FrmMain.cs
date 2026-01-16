using System;
using System.Windows.Forms;

namespace QLRapChieuPhim
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }
        private void OpenChildForm(Form frm)
        {
            pnlMain.Controls.Clear();

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            pnlMain.Controls.Add(frm);
            frm.Show();
        }

        private void mnuPhim_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmPhim());
        }

        private void mnuSuatChieu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmSuatChieu());

        }

        private void mnuBaoCao_Click(object sender, EventArgs e)
        {

        }

        private void mnuPhongChieu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmPhongChieu());
        }

        private void mnuBaoCaoDoanhThu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmBaoCao());
        }

        private void mnuBanVe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmVe());
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            OpenChildForm(new FrmPhim());
            this.Dock = DockStyle.Fill;
        }
    }
}
