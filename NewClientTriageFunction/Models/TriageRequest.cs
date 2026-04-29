using System.Text.Json.Serialization;

namespace NewClientTriageFunction.Models;

/// <summary>
/// Payload sent by Power Automate from Dataverse.
/// Maps directly to the Python form fields.
/// </summary>
public class TriageRequest
{
    [JsonPropertyName("client_firstname")]
    public string? ClientFirstName { get; set; }

    [JsonPropertyName("client_lastname")]
    public string? ClientLastName { get; set; }

    /// <summary>Voucher or FFS</summary>
    [JsonPropertyName("client_funding")]
    public string ClientFunding { get; set; } = string.Empty;

    [JsonPropertyName("client_age")]
    public int ClientAge { get; set; }

    /// <summary>never | sometimes | often</summary>
    [JsonPropertyName("q1")]
    public string Q1 { get; set; } = string.Empty;

    /// <summary>never | sometimes | often</summary>
    [JsonPropertyName("q2")]
    public string Q2 { get; set; } = string.Empty;

    /// <summary>never | sometimes | often</summary>
    [JsonPropertyName("q3")]
    public string Q3 { get; set; } = string.Empty;

    /// <summary>never | sometimes | often</summary>
    [JsonPropertyName("q4")]
    public string Q4 { get; set; } = string.Empty;

    /// <summary>never | sometimes | often</summary>
    [JsonPropertyName("q5")]
    public string Q5 { get; set; } = string.Empty;

    /// <summary>Brand and Centre | CSC Booking | Digital | Event Booking | GP / Specialist Referral</summary>
    [JsonPropertyName("client_source")]
    public string ClientSource { get; set; } = string.Empty;

    [JsonPropertyName("client_reason")]
    public string? ClientReason { get; set; }

    [JsonPropertyName("client_tell")]
    public string? ClientTell { get; set; }

    /// <summary>Yes, currently | No</summary>
    [JsonPropertyName("client_ha")]
    public string? ClientHa { get; set; }

    [JsonPropertyName("clinic")]
    public string? Clinic { get; set; }

    public string[] HearingAnswers => [Q1, Q2, Q3, Q4, Q5];
}
