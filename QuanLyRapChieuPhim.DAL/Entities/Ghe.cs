using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyRapChieuPhim.DAL.Entities
{

    [Table("Ghe")]
    public class Ghe
    {
        [Key]
        public int MaGhe { get; set; }

        public string SoGhe { get; set; }

        public int MaPhong { get; set; }
        public virtual PhongChieu PhongChieu { get; set; }
    }
}
