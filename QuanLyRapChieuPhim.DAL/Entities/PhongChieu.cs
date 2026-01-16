using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyRapChieuPhim.DAL.Entities
{
    [Table("PhongChieu")]
    public class PhongChieu
    {
        [Key]
        public int MaPhong { get; set; }

        public string TenPhong { get; set; }
        public int SoGhe { get; set; }

        public virtual ICollection<Ghe> Ghes { get; set; }
        public virtual ICollection<SuatChieu> SuatChieus { get; set; }
    }
}
