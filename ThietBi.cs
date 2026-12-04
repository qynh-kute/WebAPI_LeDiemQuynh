using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI_SuaChua_HoTen_MaSinhVien.Models
{
    [Table("ThietBi")]
    public class ThietBi
    {
        [Key]
        public int MaThietBi { get; set; }
        [Required, StringLength(150)]
        public string TenThietBi { get; set; } = string.Empty;
        [Required, StringLength(100)]
        public string LoaiThietBi { get; set; } = string.Empty;
        [Required, StringLength(100)]
        public string ViTri { get; set; } = string.Empty;
        public ICollection<PhieuSuaChua>? PhieuSuaChuas { get; set; }
    }
}
