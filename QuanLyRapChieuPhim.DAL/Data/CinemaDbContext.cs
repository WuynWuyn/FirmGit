using QuanLyRapChieuPhim.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Text;

namespace QuanLyRapChieuPhim.DAL.Data
{
    [DbConfigurationType(typeof(MySql.Data.EntityFramework.MySqlEFConfiguration))]
    public class CinemaDbContext : DbContext
    {
        public CinemaDbContext()
            : base("CinemaDB")
        {
        }

        // ===== DbSet cho từng bảng =====

        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<Phim>? Phims { get; set; }
        public DbSet<PhongChieu> PhongChieus { get; set; }
        public DbSet<Ghe> Ghes { get; set; }
        public DbSet<LoaiGiaVe> LoaiGiaVes { get; set; }
        public DbSet<SuatChieu> SuatChieus { get; set; }
        public DbSet<Ve> Ves { get; set; }
        public DbSet<DanhGiaPhim> DanhGiaPhims { get; set; }
    }
}
