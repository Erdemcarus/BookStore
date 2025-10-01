using System.ComponentModel.DataAnnotations.Schema;

namespace KitapApi.Models
{
    public class Kitap
    {
        public int Id { get; set; }
        public string KitapAdi { get; set; }
       
        [Column(TypeName = "decimal(18,2)")]
        public decimal Fiyati { get; set; }
        public string Barkod { get; set; }
        public string Resim { get; set; }
        public string Kategori { get; set; }
    }
}