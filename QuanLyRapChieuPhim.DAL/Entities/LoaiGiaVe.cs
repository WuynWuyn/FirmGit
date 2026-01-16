using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyRapChieuPhim.DAL.Entities
{
    [Table("LoaiGiaVe")]
    public class LoaiGiaVe
    {
        [Key]
        public int MaLoaiGia { get; set; }

        public string TenLoai { get; set; }
        public decimal GiaTien { get; set; }

        public virtual ICollection<Ve> Ves { get; set; }
    }
}
