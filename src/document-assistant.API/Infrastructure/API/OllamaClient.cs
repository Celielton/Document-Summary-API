using System.Text;
using System.Text.Json;

namespace DocumentAssistant.API.Infrastructure.API;

public interface IAiApiClient
{
    Task<string> GenerateSummaryAsync(string content);
}

public class OllamaApiClient(HttpClient httpClient, IConfiguration configuration) : IAiApiClient
{

    public async Task<string> GenerateSummaryAsync(string content)
    {
        var requestBody = new
        {
            model = configuration["AI:Model"] ?? "phi3:mini",
            prompt = $"What is this document about? {content}",
            max_tokens = 512,
            temperature = 0.7
        };


        var text = new StringBuilder();
        var response = await httpClient.PostAsJsonAsync("/api/generate" , requestBody);
        using var stream = await response.Content.ReadAsStreamAsync();
        using var reader = new StreamReader(stream);

        string? line;
        while ((line = await reader.ReadLineAsync()) is not null)
        {
            Console.WriteLine(line);

            var result = JsonSerializer.Deserialize<OllamaChoice>(line ?? string.Empty, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            text.AppendLine(result?.Response);
        }

        return text.ToString();
    }

    private record OllamaChoice(string Response);
}