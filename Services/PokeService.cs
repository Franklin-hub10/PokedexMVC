using System.Net.Http.Json;
using System.Text.RegularExpressions;
using PokeMVC.Models;

namespace PokeMVC.Services
{
    public class PokeService
    {
        private readonly HttpClient _http;

        public PokeService(HttpClient http) => _http = http;

        // Lista con paginación
        public async Task<PokemonPageViewModel> GetPageAsync(int page, int pageSize)
        {
            page = page < 1 ? 1 : page;
            var offset = (page - 1) * pageSize;

            var list = await _http.GetFromJsonAsync<PokemonListResponse>($"pokemon?offset={offset}&limit={pageSize}")
                       ?? new PokemonListResponse();

            var cards = list.Results.Select(item =>
            {
                // extraer id desde la URL:
                var id = ExtractId(item.Url);
                var image = $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/{id}.png";
                return new PokemonCard
                {
                    Id = id,
                    Name = Capitalize(item.Name),
                    ImageUrl = image
                };
            }).ToList();

            return new PokemonPageViewModel
            {
                Items = cards,
                Page = page,
                PageSize = pageSize,
                TotalCount = list.Count
            };
        }

        // Detalle
        public async Task<PokemonDetail?> GetDetailAsync(int id)
        {
            return await _http.GetFromJsonAsync<PokemonDetail>($"pokemon/{id}");
        }

        private static int ExtractId(string url)
        {
            // busca el número antes de la última /
            var m = Regex.Match(url, @"\/pokemon\/(\d+)\/?$", RegexOptions.IgnoreCase);
            return m.Success ? int.Parse(m.Groups[1].Value) : 0;
        }

        private static string Capitalize(string s) =>
            string.IsNullOrWhiteSpace(s) ? s : char.ToUpper(s[0]) + s[1..];
    }
}
