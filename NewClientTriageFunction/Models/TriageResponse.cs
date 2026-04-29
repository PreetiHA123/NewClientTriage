using System.Text.Json.Serialization;

namespace NewClientTriageFunction.Models;

public class TriageResponse
{
    [JsonPropertyName("triage_answer")]
    public string TriageAnswer { get; set; } = string.Empty;

    [JsonPropertyName("prediction")]
    public string Prediction { get; set; } = string.Empty;

    [JsonPropertyName("total_score")]
    public int TotalScore { get; set; }

    [JsonPropertyName("client_firstname")]
    public string? ClientFirstName { get; set; }

    [JsonPropertyName("client_lastname")]
    public string? ClientLastName { get; set; }

    [JsonPropertyName("clinic")]
    public string? Clinic { get; set; }
}
