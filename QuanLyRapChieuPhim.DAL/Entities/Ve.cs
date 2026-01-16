using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyRapChieuPhim.DAL.Entities
{
    [Table("Ve")]
    public class Ve
    {
        [Key]
        public int MaVe { get; set; }

        public int MaSuat { get; set; }
        public int MaGhe { get; set; }
        public int MaKH { get; set; }
        public int MaLoaiGia { get; set; }

        public virtual SuatChieu SuatChieu { get; set; }
        public virtual Ghe Ghe { get; set; }
        public virtual KhachHang KhachHang { get; set; }
        public virtual LoaiGiaVe LoaiGiaVe { get; set; }
    }
}
