namespace QLRapChieuPhim
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.MenuItem = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuanLy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhim = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSuatChieu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhongChieu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCaoDoanhThu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBanVe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTroGiup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHuongDan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGioiThieu = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.lblUser = new System.Windows.Forms.StatusStrip();
            this.MenuItem.SuspendLayout();
            this.SuspendLayout();
            // 
            // MenuItem
            // 
            this.MenuItem.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.MenuItem.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuQuanLy,
            this.mnuBaoCao,
            this.mnuTroGiup});
            this.MenuItem.Location = new System.Drawing.Point(0, 0);
            this.MenuItem.Name = "MenuItem";
            this.MenuItem.Size = new System.Drawing.Size(800, 28);
            this.MenuItem.TabIndex = 0;
            this.MenuItem.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuThoat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(88, 24);
            this.mnuHeThong.Text = "Hệ Thống";
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(130, 26);
            this.mnuThoat.Text = "Thoát";
            // 
            // mnuQuanLy
            // 
            this.mnuQuanLy.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPhim});
            this.mnuQuanLy.Name = "mnuQuanLy";
            this.mnuQuanLy.Size = new System.Drawing.Size(75, 24);
            this.mnuQuanLy.Text = "Quản Lý";
            // 
            // mnuPhim
            // 
            this.mnuPhim.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSuatChieu});
            this.mnuPhim.Name = "mnuPhim";
            this.mnuPhim.Size = new System.Drawing.Size(125, 26);
            this.mnuPhim.Text = "Phim";
            this.mnuPhim.Click += new System.EventHandler(this.mnuPhim_Click);
            // 
            // mnuSuatChieu
            // 
            this.mnuSuatChieu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPhongChieu});
            this.mnuSuatChieu.Name = "mnuSuatChieu";
            this.mnuSuatChieu.Size = new System.Drawing.Size(162, 26);
            this.mnuSuatChieu.Text = "Suất Chiếu";
            this.mnuSuatChieu.Click += new System.EventHandler(this.mnuSuatChieu_Click);
            // 
            // mnuPhongChieu
            // 
            this.mnuPhongChieu.Name = "mnuPhongChieu";
            this.mnuPhongChieu.Size = new System.Drawing.Size(175, 26);
            this.mnuPhongChieu.Text = "Phòng Chiếu";
            this.mnuPhongChieu.Click += new System.EventHandler(this.mnuPhongChieu_Click);
            // 
            // mnuBaoCao
            // 
            this.mnuBaoCao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBaoCaoDoanhThu});
            this.mnuBaoCao.Name = "mnuBaoCao";
            this.mnuBaoCao.Size = new System.Drawing.Size(79, 24);
            this.mnuBaoCao.Text = "Báo Cáo";
            this.mnuBaoCao.Click += new System.EventHandler(this.mnuBaoCao_Click);
            // 
            // mnuBaoCaoDoanhThu
            // 
            this.mnuBaoCaoDoanhThu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBanVe});
            this.mnuBaoCaoDoanhThu.Name = "mnuBaoCaoDoanhThu";
            this.mnuBaoCaoDoanhThu.Size = new System.Drawing.Size(164, 26);
            this.mnuBaoCaoDoanhThu.Text = "Doanh Thu";
            this.mnuBaoCaoDoanhThu.Click += new System.EventHandler(this.mnuBaoCaoDoanhThu_Click);
            // 
            // mnuBanVe
            // 
            this.mnuBanVe.Name = "mnuBanVe";
            this.mnuBanVe.Size = new System.Drawing.Size(137, 26);
            this.mnuBanVe.Text = "Vé Bán";
            this.mnuBanVe.Click += new System.EventHandler(this.mnuBanVe_Click);
            // 
            // mnuTroGiup
            // 
            this.mnuTroGiup.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHuongDan});
            this.mnuTroGiup.Name = "mnuTroGiup";
            this.mnuTroGiup.Size = new System.Drawing.Size(79, 24);
            this.mnuTroGiup.Text = "Trợ Giúp";
            // 
            // mnuHuongDan
            // 
            this.mnuHuongDan.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuGioiThieu});
            this.mnuHuongDan.Name = "mnuHuongDan";
            this.mnuHuongDan.Size = new System.Drawing.Size(230, 26);
            this.mnuHuongDan.Text = "Hướng Dẫn Sử Dụng";
            // 
            // mnuGioiThieu
            // 
            this.mnuGioiThieu.Name = "mnuGioiThieu";
            this.mnuGioiThieu.Size = new System.Drawing.Size(159, 26);
            this.mnuGioiThieu.Text = "Giới Thiệu";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 28);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(800, 422);
            this.pnlMain.TabIndex = 2;
            // 
            // lblUser
            // 
            this.lblUser.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.lblUser.Location = new System.Drawing.Point(0, 428);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(800, 22);
            this.lblUser.TabIndex = 3;
            this.lblUser.Text = "Xin chào: Admin";
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.MenuItem);
            this.MainMenuStrip = this.MenuItem;
            this.Name = "FrmMain";
            this.Text = "FrmMain";
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.MenuItem.ResumeLayout(false);
            this.MenuItem.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip MenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanLy;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCao;
        private System.Windows.Forms.ToolStripMenuItem mnuPhim;
        private System.Windows.Forms.ToolStripMenuItem mnuSuatChieu;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCaoDoanhThu;
        private System.Windows.Forms.ToolStripMenuItem mnuBanVe;
        private System.Windows.Forms.ToolStripMenuItem mnuTroGiup;
        private System.Windows.Forms.ToolStripMenuItem mnuHuongDan;
        private System.Windows.Forms.ToolStripMenuItem mnuGioiThieu;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.StatusStrip lblUser;
        private System.Windows.Forms.ToolStripMenuItem mnuPhongChieu;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
    }
}