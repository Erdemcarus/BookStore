using KitapMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace KitapMVC.Controllers
{
    public class SepetController : Controller
    {
        private static List<Kitap> _sepet = new List<Kitap>();

        // Sepet Görüntüleme
        public IActionResult Index()
        {
            return View(_sepet);
        }

        // Sepete Ekleme
        public async Task<IActionResult> Ekle(int id, [FromServices] IHttpClientFactory httpClientFactory)
        {
            var client = httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7126/api/");
            var response = await client.GetAsync($"Kitap/{id}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var kitap = System.Text.Json.JsonSerializer.Deserialize<Kitap>(json, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (kitap != null)
                    _sepet.Add(kitap);
            }

            return RedirectToAction("Index", "Sepet");
        }

        // Sepetten Silme
        public IActionResult Sil(int id)
        {
            var kitap = _sepet.FirstOrDefault(k => k.Id == id);
            if (kitap != null)
                _sepet.Remove(kitap);

            return RedirectToAction("Index");
        }
    }
}
