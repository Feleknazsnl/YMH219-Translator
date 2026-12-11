using System.Text.Json.Serialization;

namespace YMH219_Translator;

public sealed class LanguageOption
{
    public string Name { get; init; } = string.Empty;
    public string Code { get; init; } = string.Empty;

    public override string ToString() => $"{Name} ({Code})";
}

public sealed class MyMemoryResponse
{
    [JsonPropertyName("responseData")]
    public MyMemoryResponseData? ResponseData { get; set; }

    [JsonPropertyName("responseStatus")]
    public object? ResponseStatus { get; set; }

    [JsonPropertyName("responseDetails")]
    public string? ResponseDetails { get; set; }
}

public sealed class MyMemoryResponseData
{
    [JsonPropertyName("translatedText")]
    public string? TranslatedText { get; set; }
}