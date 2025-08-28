using System;
using System.Text.Json;
using System.Net.Http;
using LanzadorPreguntas.Models;

namespace LanzadorPreguntas.Services;

public class IaApiService
{
    private readonly IConfiguration _configuration;
    private readonly string _apiKey;

    public IaApiService(IConfiguration configuration)
    {
        _configuration = configuration;
        _apiKey = _configuration.GetValue<string>("APIKeys:Gemini") ?? throw new ArgumentNullException("API key for Gemini is not configured.");
    }

    public async Task<string> GenerarPregunta(string tema)
    {
        var HttpClient = new HttpClient();


        var requestBody = new
        {
            contents = new[]
            {
                new{
                    parts = new[]{
                        new {text = $"Actúa como un presentador de podcast conversacional. Genera una pregunta sobre el tema '{tema}'. Las preguntas deben ser casuales y pensadas para la introspección personal. "}
                    }
                }
            }
        };

        //serializar el objeto a JSON
        var jsonConntent = JsonSerializer.Serialize(requestBody);
        var httpContent = new StringContent(jsonConntent, System.Text.Encoding.UTF8, "application/json");

        try
        {
            //Configurar la solicitud HTTP
            
            var response = await HttpClient.PostAsync("https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key="+_apiKey, httpContent);
            response.EnsureSuccessStatusCode();
            var jsonResponse = await response.Content.ReadAsStringAsync();

            //Deserializar la respuesta JSON
            var geminiResponse = JsonSerializer.Deserialize<GeminiResponse>(jsonResponse);

            if (geminiResponse != null && geminiResponse.Candidates.Count > 0)
            {
                return geminiResponse.Candidates[0].Content.Parts[0].Text;
            }
            else
            {
                return "No se pudo generar una pregunta en este momento.";
            }
            

        }
        catch (HttpRequestException e)
        {
            // Manejar errores de la solicitud HTTP
            Console.WriteLine($"Error en la solicitud HTTP: {e.Message}");
            return "Error al comunicarse con el servicio de IA.";
        }
        
     
    }
}
