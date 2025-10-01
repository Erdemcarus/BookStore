namespace KitapApi.Models
{
    public class Favori
    {
        public int Id { get; set; }
        public int KitapId { get; set; }
        public int KullaniciId { get; set; }
    }
}