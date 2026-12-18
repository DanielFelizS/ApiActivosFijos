using ApiActivosFijos.Models;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ApiActivosFijos.Services
{
    public class AlegraApiService
    {
        private readonly HttpClient _httpClient;
        private readonly AlegraConfig _config;

        public AlegraApiService(HttpClient httpClient, IOptions<AlegraConfig> config)
        {
            _httpClient = httpClient;
            _config = config.Value;
            ConfigurarAutenticacion();
        }

        // Para autenticarse y usar correctamente la api de Alegra se requiere colocar lo siguiente:
        // Authorization Correo:Token
        // esto deberia estar en Base64, sin embargo el codigo ya lo hace automaticamente.
        // Para que la autenticacion funcione deberia colocarse los parametro en AlegraConfig que se ubica el app.settings.json

        private void ConfigurarAutenticacion()
        {
            var byteArray = Encoding.ASCII.GetBytes($"{_config.Email}:{_config.Token}");
            var base64String = Convert.ToBase64String(byteArray);

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", base64String);
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }
        /// <summary>
        /// Aqui se configuran las peticiones http para luego inyectarlos en el resto de las entidades
        /// </summary>
        public async Task<T> GetAsync<T>(string endpoint)
        {
            var response = await _httpClient.GetAsync($"{_config.BaseUrl}{endpoint}");
            var json = await HandleResponse(response);
            return JsonSerializer.Deserialize<T>(json);
        }

        public async Task<T> PostAsync<T>(string endpoint, object data)
        {
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_config.BaseUrl}{endpoint}", content);
            var responseJson = await HandleResponse(response);
            return JsonSerializer.Deserialize<T>(responseJson);
        }

        public async Task<T> PutAsync<T>(string endpoint, object data)
        {
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_config.BaseUrl}{endpoint}", content);
            var responseJson = await HandleResponse(response);
            return JsonSerializer.Deserialize<T>(responseJson);
        }

        public async Task<bool> DeleteAsync(string endpoint)
        {
            var response = await _httpClient.DeleteAsync($"{_config.BaseUrl}{endpoint}");
            return response.IsSuccessStatusCode;
        }

        private async Task<string> HandleResponse(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Error {response.StatusCode}: {errorContent}");
        }
    }
}
