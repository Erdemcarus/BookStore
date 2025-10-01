using KitapMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace KitapMVC.Controllers
{
    public class KitapMVCController : Controller
    {
        private readonly HttpClient _httpClient;

        public KitapMVCController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:5001/api/");
        }

        // Kitap Listesi

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("Kitap");

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<Kitap>()); // Hata varsa boş liste gönder
            }

            var json = await response.Content.ReadAsStringAsync();
            var kitaplar = JsonSerializer.Deserialize<List<Kitap>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(kitaplar ?? new List<Kitap>()); // Null olursa boş liste
        }


        // Kitap Detay
        public async Task<IActionResult> Detay(int id)
        {
            var response = await _httpClient.GetAsync($"Kitap/{id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();
            var kitap = JsonSerializer.Deserialize<Kitap>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(kitap);
        }
    }
}
