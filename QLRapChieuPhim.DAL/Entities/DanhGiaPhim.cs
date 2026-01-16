using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QLRapChieuPhim.DAL.Entities
{
    [Table("DanhGiaPhim")]
    public class DanhGiaPhim
    {
        [Key]
        public int MaDanhGia { get; set; }

        public int MaPhim { get; set; }

        public int SoSao { get; set; }
        public string NoiDung { get; set; }

        public virtual Phim Phim { get; set; }
    }
}
