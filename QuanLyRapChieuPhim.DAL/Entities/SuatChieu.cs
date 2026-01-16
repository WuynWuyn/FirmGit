using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyRapChieuPhim.DAL.Entities
{
    [Table("SuatChieu")]
    public class SuatChieu
    {
        [Key]
        public int MaSuat { get; set; }

        public DateTime ThoiGianBatDau { get; set; }

        public int MaPhim { get; set; }
        public int MaPhong { get; set; }

        public virtual Phim Phim { get; set; }
        public virtual PhongChieu PhongChieu { get; set; }

        public virtual ICollection<Ve> Ves { get; set; }
    }
}
