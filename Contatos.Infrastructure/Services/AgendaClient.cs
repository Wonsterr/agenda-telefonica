using Contatos.Domain.Entities;
using System.Net.Http.Json;
using System.Text.Json;

namespace Contatos.Infrastructure.Services
{
    public class AgendaClient
    {
        private readonly HttpClient _http;
        private static readonly JsonSerializerOptions _json = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public AgendaClient(string baseUrl)
        {
            _http = new HttpClient { BaseAddress = new Uri(baseUrl) };
        }

        private static async Task GarantirSucesso(HttpResponseMessage resp)
        {
            if (resp.IsSuccessStatusCode) return;

            var erro = await resp.Content.ReadFromJsonAsync<ErrorApi>(_json);
            throw new Exception(erro?.Mensagem ?? $"Erro HTTP {(int)resp.StatusCode}");
        }

        public async Task<List<Contato>> ListarAsync()
        {
            var resp = await _http.GetAsync("/api/contatos");
            await GarantirSucesso(resp);
            return await resp.Content.ReadFromJsonAsync<List<Contato>>(_json) ?? [];
        }

        public async Task<Contato> BuscarAsync(int id)
        {
            var resp = await _http.GetAsync($"/api/contatos/{id}");
            await GarantirSucesso(resp);
            return (await resp.Content.ReadFromJsonAsync<Contato>(_json))!;
        }

        public async Task<Contato> CriarAsync(Contato contato)
        {
            var resp = await _http.PostAsJsonAsync("/api/contatos", contato);
            await GarantirSucesso(resp);
            return (await resp.Content.ReadFromJsonAsync<Contato>(_json))!;
        }

        public async Task<Contato> AtualizarAsync(int id, Contato contato)
        {
            var resp = await _http.PutAsJsonAsync($"/api/contatos/{id}", contato);
            await GarantirSucesso(resp);
            return (await resp.Content.ReadFromJsonAsync<Contato>(_json))!;
        }

        public async Task ExcluirAsync(int id)
        {
            var resp = await _http.DeleteAsync($"/api/contatos/{id}");
            await GarantirSucesso(resp);
        }
    }
}
