namespace QLRapChieuPhim
{
    partial class FrmVe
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
            this.grpSuatChieu = new System.Windows.Forms.GroupBox();
            this.txtPhong = new System.Windows.Forms.TextBox();
            this.cboPhim = new System.Windows.Forms.ComboBox();
            this.txtGiaVe = new System.Windows.Forms.TextBox();
            this.cboSuatChieu = new System.Windows.Forms.ComboBox();
            this.lblGia = new System.Windows.Forms.Label();
            this.lblPhim = new System.Windows.Forms.Label();
            this.lblPhong = new System.Windows.Forms.Label();
            this.lblSuat = new System.Windows.Forms.Label();
            this.grpGhe = new System.Windows.Forms.GroupBox();
            this.dgvGhe = new System.Windows.Forms.DataGridView();
            this.grpThanhToan = new System.Windows.Forms.GroupBox();
            this.txtTien = new System.Windows.Forms.TextBox();
            this.cboThanhToan = new System.Windows.Forms.ComboBox();
            this.txtTenKH = new System.Windows.Forms.TextBox();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.lblPTTT = new System.Windows.Forms.Label();
            this.lblTenKH = new System.Windows.Forms.Label();
            this.btnBanVe = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.lbltrangthai = new System.Windows.Forms.Label();
            this.chkdaban = new System.Windows.Forms.CheckBox();
            this.chkchuaban = new System.Windows.Forms.CheckBox();
            this.grpSuatChieu.SuspendLayout();
            this.grpGhe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGhe)).BeginInit();
            this.grpThanhToan.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpSuatChieu
            // 
            this.grpSuatChieu.Controls.Add(this.txtPhong);
            this.grpSuatChieu.Controls.Add(this.cboPhim);
            this.grpSuatChieu.Controls.Add(this.txtGiaVe);
            this.grpSuatChieu.Controls.Add(this.cboSuatChieu);
            this.grpSuatChieu.Controls.Add(this.lblGia);
            this.grpSuatChieu.Controls.Add(this.lblPhim);
            this.grpSuatChieu.Controls.Add(this.lblPhong);
            this.grpSuatChieu.Controls.Add(this.lblSuat);
            this.grpSuatChieu.Location = new System.Drawing.Point(12, 12);
            this.grpSuatChieu.Name = "grpSuatChieu";
            this.grpSuatChieu.Size = new System.Drawing.Size(776, 100);
            this.grpSuatChieu.TabIndex = 0;
            this.grpSuatChieu.TabStop = false;
            this.grpSuatChieu.Text = "Thông tin suất chiếu";
            // 
            // txtPhong
            // 
            this.txtPhong.Location = new System.Drawing.Point(112, 58);
            this.txtPhong.Name = "txtPhong";
            this.txtPhong.ReadOnly = true;
            this.txtPhong.Size = new System.Drawing.Size(291, 22);
            this.txtPhong.TabIndex = 9;
            // 
            // cboPhim
            // 
            this.cboPhim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhim.FormattingEnabled = true;
            this.cboPhim.Location = new System.Drawing.Point(485, 24);
            this.cboPhim.Name = "cboPhim";
            this.cboPhim.Size = new System.Drawing.Size(272, 24);
            this.cboPhim.TabIndex = 8;
            this.cboPhim.SelectedIndexChanged += new System.EventHandler(this.cboPhim_SelectedIndexChanged);
            // 
            // txtGiaVe
            // 
            this.txtGiaVe.Location = new System.Drawing.Point(485, 61);
            this.txtGiaVe.Name = "txtGiaVe";
            this.txtGiaVe.ReadOnly = true;
            this.txtGiaVe.Size = new System.Drawing.Size(272, 22);
            this.txtGiaVe.TabIndex = 7;
            // 
            // cboSuatChieu
            // 
            this.cboSuatChieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSuatChieu.FormattingEnabled = true;
            this.cboSuatChieu.Location = new System.Drawing.Point(112, 24);
            this.cboSuatChieu.Name = "cboSuatChieu";
            this.cboSuatChieu.Size = new System.Drawing.Size(291, 24);
            this.cboSuatChieu.TabIndex = 4;
            this.cboSuatChieu.SelectedIndexChanged += new System.EventHandler(this.cboSuatChieu_SelectedIndexChanged);
            // 
            // lblGia
            // 
            this.lblGia.AutoSize = true;
            this.lblGia.Location = new System.Drawing.Point(431, 64);
            this.lblGia.Name = "lblGia";
            this.lblGia.Size = new System.Drawing.Size(48, 16);
            this.lblGia.TabIndex = 3;
            this.lblGia.Text = "Giá Vé";
            // 
            // lblPhim
            // 
            this.lblPhim.AutoSize = true;
            this.lblPhim.Location = new System.Drawing.Point(431, 27);
            this.lblPhim.Name = "lblPhim";
            this.lblPhim.Size = new System.Drawing.Size(37, 16);
            this.lblPhim.TabIndex = 2;
            this.lblPhim.Text = "Phim";
            // 
            // lblPhong
            // 
            this.lblPhong.AutoSize = true;
            this.lblPhong.Location = new System.Drawing.Point(18, 64);
            this.lblPhong.Name = "lblPhong";
            this.lblPhong.Size = new System.Drawing.Size(46, 16);
            this.lblPhong.TabIndex = 1;
            this.lblPhong.Text = "Phòng";
            // 
            // lblSuat
            // 
            this.lblSuat.AutoSize = true;
            this.lblSuat.Location = new System.Drawing.Point(18, 27);
            this.lblSuat.Name = "lblSuat";
            this.lblSuat.Size = new System.Drawing.Size(71, 16);
            this.lblSuat.TabIndex = 0;
            this.lblSuat.Text = "Suất Chiếu";
            // 
            // grpGhe
            // 
            this.grpGhe.Controls.Add(this.dgvGhe);
            this.grpGhe.Location = new System.Drawing.Point(12, 118);
            this.grpGhe.Name = "grpGhe";
            this.grpGhe.Size = new System.Drawing.Size(776, 177);
            this.grpGhe.TabIndex = 1;
            this.grpGhe.TabStop = false;
            this.grpGhe.Text = "Thông tin ghế";
            // 
            // dgvGhe
            // 
            this.dgvGhe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGhe.Location = new System.Drawing.Point(6, 21);
            this.dgvGhe.Name = "dgvGhe";
            this.dgvGhe.RowHeadersWidth = 51;
            this.dgvGhe.RowTemplate.Height = 24;
            this.dgvGhe.Size = new System.Drawing.Size(764, 150);
            this.dgvGhe.TabIndex = 0;
            this.dgvGhe.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGhe_CellContentClick);
            this.dgvGhe.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGhe_CellValueChanged);
            this.dgvGhe.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvGhe_CurrentCellDirtyStateChanged);
            // 
            // grpThanhToan
            // 
            this.grpThanhToan.Controls.Add(this.chkchuaban);
            this.grpThanhToan.Controls.Add(this.chkdaban);
            this.grpThanhToan.Controls.Add(this.lbltrangthai);
            this.grpThanhToan.Controls.Add(this.txtTien);
            this.grpThanhToan.Controls.Add(this.cboThanhToan);
            this.grpThanhToan.Controls.Add(this.txtTenKH);
            this.grpThanhToan.Controls.Add(this.txtSDT);
            this.grpThanhToan.Controls.Add(this.lblSDT);
            this.grpThanhToan.Controls.Add(this.lblTongTien);
            this.grpThanhToan.Controls.Add(this.lblPTTT);
            this.grpThanhToan.Controls.Add(this.lblTenKH);
            this.grpThanhToan.Location = new System.Drawing.Point(12, 296);
            this.grpThanhToan.Name = "grpThanhToan";
            this.grpThanhToan.Size = new System.Drawing.Size(776, 156);
            this.grpThanhToan.TabIndex = 1;
            this.grpThanhToan.TabStop = false;
            this.grpThanhToan.Text = "Thanh toán";
            // 
            // txtTien
            // 
            this.txtTien.Location = new System.Drawing.Point(562, 88);
            this.txtTien.Name = "txtTien";
            this.txtTien.Size = new System.Drawing.Size(178, 22);
            this.txtTien.TabIndex = 8;
            // 
            // cboThanhToan
            // 
            this.cboThanhToan.FormattingEnabled = true;
            this.cboThanhToan.Location = new System.Drawing.Point(290, 61);
            this.cboThanhToan.Name = "cboThanhToan";
            this.cboThanhToan.Size = new System.Drawing.Size(279, 24);
            this.cboThanhToan.TabIndex = 7;
            // 
            // txtTenKH
            // 
            this.txtTenKH.Location = new System.Drawing.Point(131, 24);
            this.txtTenKH.Name = "txtTenKH";
            this.txtTenKH.Size = new System.Drawing.Size(242, 22);
            this.txtTenKH.TabIndex = 6;
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(485, 24);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(255, 22);
            this.txtSDT.TabIndex = 5;
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(431, 27);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(34, 16);
            this.lblSDT.TabIndex = 3;
            this.lblSDT.Text = "SĐT";
            // 
            // lblTongTien
            // 
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Location = new System.Drawing.Point(493, 88);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(63, 16);
            this.lblTongTien.TabIndex = 2;
            this.lblTongTien.Text = "Tổng tiền";
            // 
            // lblPTTT
            // 
            this.lblPTTT.AutoSize = true;
            this.lblPTTT.Location = new System.Drawing.Point(155, 64);
            this.lblPTTT.Name = "lblPTTT";
            this.lblPTTT.Size = new System.Drawing.Size(80, 16);
            this.lblPTTT.TabIndex = 1;
            this.lblPTTT.Text = "Thanh Toán";
            // 
            // lblTenKH
            // 
            this.lblTenKH.AutoSize = true;
            this.lblTenKH.Location = new System.Drawing.Point(18, 27);
            this.lblTenKH.Name = "lblTenKH";
            this.lblTenKH.Size = new System.Drawing.Size(107, 16);
            this.lblTenKH.TabIndex = 0;
            this.lblTenKH.Text = "Tên Khách Hàng";
            // 
            // btnBanVe
            // 
            this.btnBanVe.Location = new System.Drawing.Point(124, 458);
            this.btnBanVe.Name = "btnBanVe";
            this.btnBanVe.Size = new System.Drawing.Size(75, 23);
            this.btnBanVe.TabIndex = 2;
            this.btnBanVe.Text = "Bán vé";
            this.btnBanVe.UseVisualStyleBackColor = true;
            this.btnBanVe.Click += new System.EventHandler(this.btnBanVe_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(340, 458);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(75, 23);
            this.btnLamMoi.TabIndex = 3;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(560, 458);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(75, 23);
            this.btnDong.TabIndex = 4;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // lbltrangthai
            // 
            this.lbltrangthai.AutoSize = true;
            this.lbltrangthai.Location = new System.Drawing.Point(226, 127);
            this.lbltrangthai.Name = "lbltrangthai";
            this.lbltrangthai.Size = new System.Drawing.Size(67, 16);
            this.lbltrangthai.TabIndex = 9;
            this.lbltrangthai.Text = "Trạng thái";
            // 
            // chkdaban
            // 
            this.chkdaban.AutoSize = true;
            this.chkdaban.Location = new System.Drawing.Point(328, 127);
            this.chkdaban.Name = "chkdaban";
            this.chkdaban.Size = new System.Drawing.Size(110, 20);
            this.chkdaban.TabIndex = 10;
            this.chkdaban.Text = "Đã thanh toán";
            this.chkdaban.UseVisualStyleBackColor = true;
            this.chkdaban.CheckedChanged += new System.EventHandler(this.chbdaban_CheckedChanged);
            // 
            // chkchuaban
            // 
            this.chkchuaban.AutoSize = true;
            this.chkchuaban.Location = new System.Drawing.Point(470, 127);
            this.chkchuaban.Name = "chkchuaban";
            this.chkchuaban.Size = new System.Drawing.Size(124, 20);
            this.chkchuaban.TabIndex = 11;
            this.chkchuaban.Text = "Chưa thanh toán";
            this.chkchuaban.UseVisualStyleBackColor = true;
            this.chkchuaban.CheckedChanged += new System.EventHandler(this.chbchuaban_CheckedChanged);
            // 
            // FrmVe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 493);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnBanVe);
            this.Controls.Add(this.grpGhe);
            this.Controls.Add(this.grpThanhToan);
            this.Controls.Add(this.grpSuatChieu);
            this.Name = "FrmVe";
            this.Text = "FrmVe";
            this.Load += new System.EventHandler(this.FrmVe_Load);
            this.grpSuatChieu.ResumeLayout(false);
            this.grpSuatChieu.PerformLayout();
            this.grpGhe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGhe)).EndInit();
            this.grpThanhToan.ResumeLayout(false);
            this.grpThanhToan.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpSuatChieu;
        private System.Windows.Forms.GroupBox grpGhe;
        private System.Windows.Forms.GroupBox grpThanhToan;
        private System.Windows.Forms.Button btnBanVe;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.Label lblPhim;
        private System.Windows.Forms.Label lblPhong;
        private System.Windows.Forms.Label lblSuat;
        private System.Windows.Forms.TextBox txtGiaVe;
        private System.Windows.Forms.ComboBox cboSuatChieu;
        private System.Windows.Forms.DataGridView dgvGhe;
        private System.Windows.Forms.ComboBox cboThanhToan;
        private System.Windows.Forms.TextBox txtTenKH;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Label lblPTTT;
        private System.Windows.Forms.Label lblTenKH;
        private System.Windows.Forms.ComboBox cboPhim;
        private System.Windows.Forms.TextBox txtTien;
        private System.Windows.Forms.TextBox txtPhong;
        private System.Windows.Forms.CheckBox chkchuaban;
        private System.Windows.Forms.CheckBox chkdaban;
        private System.Windows.Forms.Label lbltrangthai;
    }
}