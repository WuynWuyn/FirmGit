using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyRapChieuPhim.DAL.Entities
{
    [Table("NhanVien")]
    public class NhanVien
    {
        [Key]
        public int MaNV { get; set; }

        public string HoTen { get; set; }
        public string VaiTro { get; set; }
        public string TrangThai { get; set; }
    }
}
