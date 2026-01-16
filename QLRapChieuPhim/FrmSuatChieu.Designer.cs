namespace QLRapChieuPhim
{
    partial class FrmSuatChieu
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
            this.dgvSuatChieu = new System.Windows.Forms.DataGridView();
            this.lblLichChieu = new System.Windows.Forms.Label();
            this.lblPhim = new System.Windows.Forms.Label();
            this.lblNgayChieu = new System.Windows.Forms.Label();
            this.lblGioBatDau = new System.Windows.Forms.Label();
            this.lblGioKetThuc = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cboPhong = new System.Windows.Forms.ComboBox();
            this.lblPhongChieu = new System.Windows.Forms.Label();
            this.txtGiaVe = new System.Windows.Forms.TextBox();
            this.lblGiave = new System.Windows.Forms.Label();
            this.dtpGioKetThuc = new System.Windows.Forms.DateTimePicker();
            this.dtpGioBatDau = new System.Windows.Forms.DateTimePicker();
            this.dtpNgayChieu = new System.Windows.Forms.DateTimePicker();
            this.cboPhim = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuatChieu)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvSuatChieu
            // 
            this.dgvSuatChieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSuatChieu.Location = new System.Drawing.Point(12, 27);
            this.dgvSuatChieu.Name = "dgvSuatChieu";
            this.dgvSuatChieu.RowHeadersWidth = 51;
            this.dgvSuatChieu.RowTemplate.Height = 24;
            this.dgvSuatChieu.Size = new System.Drawing.Size(776, 203);
            this.dgvSuatChieu.TabIndex = 0;
            this.dgvSuatChieu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSuatChieu_CellClick);
            // 
            // lblLichChieu
            // 
            this.lblLichChieu.AutoSize = true;
            this.lblLichChieu.Location = new System.Drawing.Point(9, 8);
            this.lblLichChieu.Name = "lblLichChieu";
            this.lblLichChieu.Size = new System.Drawing.Size(101, 16);
            this.lblLichChieu.TabIndex = 1;
            this.lblLichChieu.Text = "Lịch Chiếu Phim";
            // 
            // lblPhim
            // 
            this.lblPhim.AutoSize = true;
            this.lblPhim.Location = new System.Drawing.Point(153, 18);
            this.lblPhim.Name = "lblPhim";
            this.lblPhim.Size = new System.Drawing.Size(37, 16);
            this.lblPhim.TabIndex = 2;
            this.lblPhim.Text = "Phim";
            // 
            // lblNgayChieu
            // 
            this.lblNgayChieu.AutoSize = true;
            this.lblNgayChieu.Location = new System.Drawing.Point(24, 43);
            this.lblNgayChieu.Name = "lblNgayChieu";
            this.lblNgayChieu.Size = new System.Drawing.Size(77, 16);
            this.lblNgayChieu.TabIndex = 3;
            this.lblNgayChieu.Text = "Ngày Chiếu";
            // 
            // lblGioBatDau
            // 
            this.lblGioBatDau.AutoSize = true;
            this.lblGioBatDau.Location = new System.Drawing.Point(313, 43);
            this.lblGioBatDau.Name = "lblGioBatDau";
            this.lblGioBatDau.Size = new System.Drawing.Size(77, 16);
            this.lblGioBatDau.TabIndex = 4;
            this.lblGioBatDau.Text = "Giờ bắt Đầu";
            // 
            // lblGioKetThuc
            // 
            this.lblGioKetThuc.AutoSize = true;
            this.lblGioKetThuc.Location = new System.Drawing.Point(565, 43);
            this.lblGioKetThuc.Name = "lblGioKetThuc";
            this.lblGioKetThuc.Size = new System.Drawing.Size(76, 16);
            this.lblGioKetThuc.TabIndex = 5;
            this.lblGioKetThuc.Text = "Giờ kết thúc";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cboPhong);
            this.groupBox1.Controls.Add(this.lblPhongChieu);
            this.groupBox1.Controls.Add(this.txtGiaVe);
            this.groupBox1.Controls.Add(this.lblGiave);
            this.groupBox1.Controls.Add(this.dtpGioKetThuc);
            this.groupBox1.Controls.Add(this.dtpGioBatDau);
            this.groupBox1.Controls.Add(this.dtpNgayChieu);
            this.groupBox1.Controls.Add(this.cboPhim);
            this.groupBox1.Controls.Add(this.lblPhim);
            this.groupBox1.Controls.Add(this.lblNgayChieu);
            this.groupBox1.Controls.Add(this.lblGioKetThuc);
            this.groupBox1.Controls.Add(this.lblGioBatDau);
            this.groupBox1.Location = new System.Drawing.Point(12, 236);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(776, 133);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin phim";
            // 
            // cboPhong
            // 
            this.cboPhong.FormattingEnabled = true;
            this.cboPhong.Location = new System.Drawing.Point(247, 105);
            this.cboPhong.Name = "cboPhong";
            this.cboPhong.Size = new System.Drawing.Size(121, 24);
            this.cboPhong.TabIndex = 14;
            // 
            // lblPhongChieu
            // 
            this.lblPhongChieu.AutoSize = true;
            this.lblPhongChieu.Location = new System.Drawing.Point(146, 108);
            this.lblPhongChieu.Name = "lblPhongChieu";
            this.lblPhongChieu.Size = new System.Drawing.Size(83, 16);
            this.lblPhongChieu.TabIndex = 13;
            this.lblPhongChieu.Text = "Phòng Chiếu";
            // 
            // txtGiaVe
            // 
            this.txtGiaVe.Location = new System.Drawing.Point(646, 105);
            this.txtGiaVe.Name = "txtGiaVe";
            this.txtGiaVe.Size = new System.Drawing.Size(100, 22);
            this.txtGiaVe.TabIndex = 12;
            // 
            // lblGiave
            // 
            this.lblGiave.AutoSize = true;
            this.lblGiave.Location = new System.Drawing.Point(537, 108);
            this.lblGiave.Name = "lblGiave";
            this.lblGiave.Size = new System.Drawing.Size(46, 16);
            this.lblGiave.TabIndex = 11;
            this.lblGiave.Text = "Giá vé";
            // 
            // dtpGioKetThuc
            // 
            this.dtpGioKetThuc.Location = new System.Drawing.Point(570, 72);
            this.dtpGioKetThuc.Name = "dtpGioKetThuc";
            this.dtpGioKetThuc.Size = new System.Drawing.Size(200, 22);
            this.dtpGioKetThuc.TabIndex = 10;
            // 
            // dtpGioBatDau
            // 
            this.dtpGioBatDau.Location = new System.Drawing.Point(317, 72);
            this.dtpGioBatDau.Name = "dtpGioBatDau";
            this.dtpGioBatDau.Size = new System.Drawing.Size(200, 22);
            this.dtpGioBatDau.TabIndex = 9;
            this.dtpGioBatDau.ValueChanged += new System.EventHandler(this.dtpGioBatDau_ValueChanged);
            // 
            // dtpNgayChieu
            // 
            this.dtpNgayChieu.Location = new System.Drawing.Point(27, 72);
            this.dtpNgayChieu.Name = "dtpNgayChieu";
            this.dtpNgayChieu.Size = new System.Drawing.Size(200, 22);
            this.dtpNgayChieu.TabIndex = 8;
            // 
            // cboPhim
            // 
            this.cboPhim.FormattingEnabled = true;
            this.cboPhim.Location = new System.Drawing.Point(196, 10);
            this.cboPhim.Name = "cboPhim";
            this.cboPhim.Size = new System.Drawing.Size(461, 24);
            this.cboPhim.TabIndex = 7;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnLamMoi);
            this.groupBox2.Controls.Add(this.btnXoa);
            this.groupBox2.Controls.Add(this.btnSua);
            this.groupBox2.Controls.Add(this.btnThem);
            this.groupBox2.Location = new System.Drawing.Point(12, 375);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(776, 63);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(671, 28);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(75, 23);
            this.btnLamMoi.TabIndex = 4;
            this.btnLamMoi.Text = "Làm Mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(475, 28);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 23);
            this.btnXoa.TabIndex = 3;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(247, 28);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 23);
            this.btnSua.TabIndex = 2;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(27, 28);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 23);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // FrmSuatChieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvSuatChieu);
            this.Name = "FrmSuatChieu";
            this.Load += new System.EventHandler(this.FrmSuatChieu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuatChieu)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSuatChieu;
        private System.Windows.Forms.Label lblLichChieu;
        private System.Windows.Forms.Label lblPhim;
        private System.Windows.Forms.Label lblNgayChieu;
        private System.Windows.Forms.Label lblGioBatDau;
        private System.Windows.Forms.Label lblGioKetThuc;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker dtpGioKetThuc;
        private System.Windows.Forms.DateTimePicker dtpGioBatDau;
        private System.Windows.Forms.DateTimePicker dtpNgayChieu;
        private System.Windows.Forms.ComboBox cboPhim;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.TextBox txtGiaVe;
        private System.Windows.Forms.Label lblGiave;
        private System.Windows.Forms.ComboBox cboPhong;
        private System.Windows.Forms.Label lblPhongChieu;
    }
}