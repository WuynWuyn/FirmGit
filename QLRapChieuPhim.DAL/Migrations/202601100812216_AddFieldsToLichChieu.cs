namespace QLRapChieuPhim.DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddFieldsToLichChieu : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DanhGiaPhim",
                c => new
                    {
                        MaDanhGia = c.Int(nullable: false, identity: true),
                        MaPhim = c.Int(nullable: false),
                        MaKH = c.Int(nullable: false),
                        SoSao = c.Int(nullable: false),
                        NoiDung = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.MaDanhGia)
                .ForeignKey("dbo.KhachHang", t => t.MaKH, cascadeDelete: true)
                .ForeignKey("dbo.Phim", t => t.MaPhim, cascadeDelete: true)
                .Index(t => t.MaPhim)
                .Index(t => t.MaKH);
            
            CreateTable(
                "dbo.KhachHang",
                c => new
                    {
                        MaKH = c.Int(nullable: false, identity: true),
                        TenKH = c.String(unicode: false),
                        DienThoai = c.String(unicode: false),
                        Email = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.MaKH);
            
            CreateTable(
                "dbo.Ve",
                c => new
                    {
                        VeId = c.Int(nullable: false, identity: true),
                        LichChieuId = c.Int(nullable: false),
                        GheId = c.Int(nullable: false),
                        TrangThai = c.String(unicode: false),
                        SuatChieu_MaSuat = c.Int(),
                        LichChieu_MaLich = c.Int(),
                        KhachHang_MaKH = c.Int(),
                        LoaiGiaVe_MaLoaiGia = c.Int(),
                    })
                .PrimaryKey(t => t.VeId)
                .ForeignKey("dbo.SuatChieu", t => t.SuatChieu_MaSuat)
                .ForeignKey("dbo.Ghe", t => t.GheId, cascadeDelete: true)
                .ForeignKey("dbo.LichChieux", t => t.LichChieu_MaLich)
                .ForeignKey("dbo.KhachHang", t => t.KhachHang_MaKH)
                .ForeignKey("dbo.LoaiGiaVe", t => t.LoaiGiaVe_MaLoaiGia)
                .Index(t => t.GheId)
                .Index(t => t.SuatChieu_MaSuat)
                .Index(t => t.LichChieu_MaLich)
                .Index(t => t.KhachHang_MaKH)
                .Index(t => t.LoaiGiaVe_MaLoaiGia);
            
            CreateTable(
                "dbo.Ghe",
                c => new
                    {
                        GheId = c.Int(nullable: false, identity: true),
                        PhongId = c.Int(nullable: false),
                        TenGhe = c.String(unicode: false),
                        Phong_MaPhong = c.Int(),
                    })
                .PrimaryKey(t => t.GheId)
                .ForeignKey("dbo.PhongChieu", t => t.Phong_MaPhong)
                .Index(t => t.Phong_MaPhong);
            
            CreateTable(
                "dbo.PhongChieu",
                c => new
                    {
                        MaPhong = c.Int(nullable: false, identity: true),
                        TenPhong = c.String(unicode: false),
                        SoGhe = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.MaPhong);
            
            CreateTable(
                "dbo.SuatChieu",
                c => new
                    {
                        MaSuat = c.Int(nullable: false, identity: true),
                        ThoiGianBatDau = c.DateTime(nullable: false, precision: 0),
                        MaPhim = c.Int(nullable: false),
                        MaPhong = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.MaSuat)
                .ForeignKey("dbo.Phim", t => t.MaPhim, cascadeDelete: true)
                .ForeignKey("dbo.PhongChieu", t => t.MaPhong, cascadeDelete: true)
                .Index(t => t.MaPhim)
                .Index(t => t.MaPhong);
            
            CreateTable(
                "dbo.Phim",
                c => new
                    {
                        MaPhim = c.Int(nullable: false, identity: true),
                        TenPhim = c.String(unicode: false),
                        TheLoai = c.String(unicode: false),
                        ThoiLuong = c.Int(nullable: false),
                        MoTa = c.String(unicode: false),
                        NgayKhoiChieu = c.DateTime(nullable: false, precision: 0),
                        NgayKetThuc = c.DateTime(precision: 0),
                    })
                .PrimaryKey(t => t.MaPhim);
            
            CreateTable(
                "dbo.LichChieux",
                c => new
                    {
                        MaLich = c.Int(nullable: false, identity: true),
                        PhimId = c.Int(nullable: false),
                        PhongId = c.Int(nullable: false),
                        NgayChieu = c.DateTime(nullable: false, precision: 0),
                        GioBatDau = c.Time(nullable: false, precision: 0),
                        GioKetThuc = c.Time(nullable: false, precision: 0),
                        GiaVe = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Phim_MaPhim = c.Int(),
                        Phong_MaPhong = c.Int(),
                    })
                .PrimaryKey(t => t.MaLich)
                .ForeignKey("dbo.Phim", t => t.Phim_MaPhim)
                .ForeignKey("dbo.PhongChieu", t => t.Phong_MaPhong)
                .Index(t => t.Phim_MaPhim)
                .Index(t => t.Phong_MaPhong);
            
            CreateTable(
                "dbo.LoaiGiaVe",
                c => new
                    {
                        MaLoaiGia = c.Int(nullable: false, identity: true),
                        TenLoai = c.String(unicode: false),
                        GiaTien = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.MaLoaiGia);
            
            CreateTable(
                "dbo.NhanVien",
                c => new
                    {
                        MaNV = c.Int(nullable: false, identity: true),
                        HoTen = c.String(unicode: false),
                        VaiTro = c.String(unicode: false),
                        TrangThai = c.String(unicode: false),
                    })
                .PrimaryKey(t => t.MaNV);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Ve", "LoaiGiaVe_MaLoaiGia", "dbo.LoaiGiaVe");
            DropForeignKey("dbo.Ve", "KhachHang_MaKH", "dbo.KhachHang");
            DropForeignKey("dbo.Ve", "LichChieu_MaLich", "dbo.LichChieux");
            DropForeignKey("dbo.LichChieux", "Phong_MaPhong", "dbo.PhongChieu");
            DropForeignKey("dbo.LichChieux", "Phim_MaPhim", "dbo.Phim");
            DropForeignKey("dbo.Ve", "GheId", "dbo.Ghe");
            DropForeignKey("dbo.Ve", "SuatChieu_MaSuat", "dbo.SuatChieu");
            DropForeignKey("dbo.SuatChieu", "MaPhong", "dbo.PhongChieu");
            DropForeignKey("dbo.SuatChieu", "MaPhim", "dbo.Phim");
            DropForeignKey("dbo.DanhGiaPhim", "MaPhim", "dbo.Phim");
            DropForeignKey("dbo.Ghe", "Phong_MaPhong", "dbo.PhongChieu");
            DropForeignKey("dbo.DanhGiaPhim", "MaKH", "dbo.KhachHang");
            DropIndex("dbo.LichChieux", new[] { "Phong_MaPhong" });
            DropIndex("dbo.LichChieux", new[] { "Phim_MaPhim" });
            DropIndex("dbo.SuatChieu", new[] { "MaPhong" });
            DropIndex("dbo.SuatChieu", new[] { "MaPhim" });
            DropIndex("dbo.Ghe", new[] { "Phong_MaPhong" });
            DropIndex("dbo.Ve", new[] { "LoaiGiaVe_MaLoaiGia" });
            DropIndex("dbo.Ve", new[] { "KhachHang_MaKH" });
            DropIndex("dbo.Ve", new[] { "LichChieu_MaLich" });
            DropIndex("dbo.Ve", new[] { "SuatChieu_MaSuat" });
            DropIndex("dbo.Ve", new[] { "GheId" });
            DropIndex("dbo.DanhGiaPhim", new[] { "MaKH" });
            DropIndex("dbo.DanhGiaPhim", new[] { "MaPhim" });
            DropTable("dbo.NhanVien");
            DropTable("dbo.LoaiGiaVe");
            DropTable("dbo.LichChieux");
            DropTable("dbo.Phim");
            DropTable("dbo.SuatChieu");
            DropTable("dbo.PhongChieu");
            DropTable("dbo.Ghe");
            DropTable("dbo.Ve");
            DropTable("dbo.KhachHang");
            DropTable("dbo.DanhGiaPhim");
        }
    }
}
