using KitapMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace KitapMVC.Controllers
{
    public class KategoriMVCController : Controller
    {
        private readonly HttpClient _httpClient;

        public KategoriMVCController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:5001/api/");
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("Kategori");
            if (!response.IsSuccessStatusCode)
                return View(new List<Kategori>());

            var json = await response.Content.ReadAsStringAsync();
            var kategoriler = JsonSerializer.Deserialize<List<Kategori>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(kategoriler);
        }
    }
}
