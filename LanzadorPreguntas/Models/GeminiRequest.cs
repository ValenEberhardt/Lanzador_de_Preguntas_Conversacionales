using System;
using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace LanzadorPreguntas.Models;

public class GeminiRequest
{
    [JsonPropertyName("contents")]
    public required List<Content> Contents { get; set; }
}

public class Content
{
    [JsonPropertyName("parts")]
    public required List<Part> Parts { get; set; }
}

public class Part
{
    [JsonPropertyName("text")]
    public required string Text { get; set; }
}