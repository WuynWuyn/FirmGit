using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QLRapChieuPhim.DAL.Entities
{
    [Table("SuatChieu")]
    public class SuatChieu
    {
        [Key]
        public int MaSuat { get; set; }

        public int MaPhim { get; set; }
        public int MaPhong { get; set; }

        public DateTime NgayChieu { get; set; }

        [Column(TypeName = "time")]
        public TimeSpan GioBatDau { get; set; }

        [Column("GiaVeCoBan")]
        public decimal GiaVe { get; set; }

        // ====== NAVIGATION ======
        public virtual Phim Phim { get; set; }
        public virtual PhongChieu PhongChieu { get; set; }

        // ====== HIỂN THỊ COMBOBOX ======
        [NotMapped]
        public string HienThi
        {
            get
            {
                return $"{Phim.TenPhim}| {PhongChieu?.TenPhong} | {NgayChieu:dd/MM/yyyy} | {GioBatDau}";
            }
           
        }
    }
}
