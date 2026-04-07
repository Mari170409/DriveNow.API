using DriveNow.API.Models;

namespace DriveNow.API.Services
{
    public class ViaCepServices
    {
        private readonly HttpClient _httpClient;
        public ViaCepServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ViaCepResponse> BuscarEnderecoAsync(string cep)
        {
            var endereco = await _httpClient.GetFromJsonAsync<ViaCepResponse>($"https://viacep.com.br/ws/{cep}/json/");
            return endereco;
        }
    }
}
