using QLRapChieuPhim.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Net.NetworkInformation;
using System.Text;

namespace QLRapChieuPhim.DAL.Data
{
    [DbConfigurationType(typeof(MySql.Data.EntityFramework.MySqlEFConfiguration))]
    public class CinemaDbContext : DbContext
    {
        public CinemaDbContext()
            : base("CinemaDbContext")
        {
        }

        // ===== DbSet cho từng bảng =====
        public DbSet<Phim> Phims { get; set; }
        public DbSet<PhongChieu> PhongChieux { get; set; }
        public DbSet<Ghe> Ghes { get; set; }
       
        public DbSet<SuatChieu> SuatChieus { get; set; }
        public DbSet<Ve> Ves { get; set; }
        public DbSet<DanhGiaPhim> DanhGiaPhims { get; set; }
       

    }
}
