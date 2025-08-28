using System;
using System.Text.Json.Serialization;

namespace LanzadorPreguntas.Models;

public class GeminiResponse
{
    [JsonPropertyName("candidates")]
    public required List<Candidate> Candidates { get; set; }

}

public class Candidate
{
    [JsonPropertyName("content")]
    public required Content Content { get; set; }
}
