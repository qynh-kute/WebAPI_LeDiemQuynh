using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI_SuaChua_HoTen_MaSinhVien.Models
{
    [Table("PhieuSuaChua")]
    public class PhieuSuaChua
    {
        [Key]
        public int MaPhieu { get; set; }
        [Required]
        public DateTime NgayTiepNhan { get; set; }
        [Required, Range(0, double.MaxValue)]
        public decimal ChiPhiSua { get; set; }
        [Required, StringLength(50)]
        public string TrangThai { get; set; } = string.Empty;
        public int MaThietBi { get; set; }
        [ForeignKey("MaThietBi")]
        public ThietBi? ThietBi { get; set; }
    }
}
