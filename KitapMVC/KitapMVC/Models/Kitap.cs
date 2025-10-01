namespace KitapMVC.Models
{
    public class Kitap
    {
        public int Id { get; set; }
        public string KitapAdi { get; set; }=string.Empty;
        public string Barkod { get; set; }
        public decimal Fiyati { get; set; }
        public string Resim { get; set; }
        public string Kategori { get; set; } = string.Empty;
    }
}
