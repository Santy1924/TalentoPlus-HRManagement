using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using TalentoPlus.Web.Services.Interfaces;

namespace TalentoPlus.Web.Services
{
    public class GeminiAiService : IAiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GeminiAiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["Gemini:ApiKey"];
        }

        public async Task<string> ProcessQueryAsync(string question)
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                return "Error: Gemini API Key no configurada.";
            }

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = $"Eres un asistente de RRHH. Responde a la siguiente pregunta sobre los datos de empleados: {question}. Si la pregunta requiere consultar la base de datos, genera un JSON con los filtros necesarios. Por ahora, solo responde con texto simulado." }
                        }
                    }
                }
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-latest:generateContent?key={_apiKey}", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return $"Error al consultar Gemini: {response.StatusCode} - {errorContent}";
            }

            var responseString = await response.Content.ReadAsStringAsync();
            // Parse response logic here (simplified for now)
            return "Respuesta simulada de Gemini (Falta implementar parsing real)";
        }
    }
}
