using System.Net;
using System.Text.Json;
using Azure.Identity;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using NewClientTriageFunction.Data;
using NewClientTriageFunction.Helpers;
using NewClientTriageFunction.Models;
using NewClientTriageFunction.Services;

namespace NewClientTriageFunction.Functions;

public class TriageFunction(
    OnnxInferenceService onnx,
    ClientDataRepository repository,
    ClientSecretCredential credential,
    ILogger<TriageFunction> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    [Function("Triage")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "triage")] HttpRequestData req)
    {
        // ── 1. Parse request ────────────────────────────────────────────────────
        TriageRequest? input;
        try
        {
            input = await JsonSerializer.DeserializeAsync<TriageRequest>(req.Body, JsonOptions);
            if (input is null) return BadRequest(req, "Request body is empty.");
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "Invalid JSON in request body.");
            return BadRequest(req, $"Invalid JSON: {ex.Message}");
        }

        // ── 2. Validate required fields ─────────────────────────────────────────
        var validationError = Validate(input);
        if (validationError is not null)
            return BadRequest(req, validationError);

        // ── 3. Feature engineering ──────────────────────────────────────────────
        var features = FeatureTransformer.Transform(input.ClientAge, input.HearingAnswers, input.ClientSource);
        var totalScore = FeatureTransformer.ComputeTotalScore(input.HearingAnswers);

        // ── 4. ONNX inference ───────────────────────────────────────────────────
        string prediction;
        try
        {
            prediction = onnx.Predict(features);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "ONNX inference failed.");
            return ErrorResponse(req, "Model inference failed.");
        }

        // ── 5. Business triage rules (ported 1:1 from Python) ──────────────────
        var triageAnswer = DetermineTriageAnswer(input, prediction);

        // ── 6. Persist to PostgreSQL ────────────────────────────────────────────
        var clientIp = req.Headers.TryGetValues("X-Client-Ip", out var ips)
            ? ips.First()
            : req.Headers.TryGetValues("X-Forwarded-For", out var fwd) ? fwd.First() : "unknown";

        await repository.SaveAsync(new ClientData
        {
            ClientFirstName = input.ClientFirstName,
            ClientLastName = input.ClientLastName,
            ClientFunding = input.ClientFunding,
            ClientAge = input.ClientAge,
            Q1 = input.Q1,
            Q2 = input.Q2,
            Q3 = input.Q3,
            Q4 = input.Q4,
            Q5 = input.Q5,
            TotalScore = totalScore,
            ClientSource = input.ClientSource,
            TriageAnswer = triageAnswer,
            Prediction = prediction,
            ClientReason = input.ClientReason,
            ClientTell = input.ClientTell,
            ClientHa = input.ClientHa,
            ClientIp = clientIp,
            Clinic = input.Clinic
        });

        // ── 7. Return result ────────────────────────────────────────────────────
        var response = new TriageResponse
        {
            TriageAnswer = triageAnswer,
            Prediction = prediction,
            TotalScore = totalScore,
            ClientFirstName = input.ClientFirstName,
            ClientLastName = input.ClientLastName,
            Clinic = input.Clinic
        };

        logger.LogInformation("Triage complete: {Prediction} → {TriageAnswer}", prediction, triageAnswer);

        var ok = req.CreateResponse(HttpStatusCode.OK);
        await ok.WriteAsJsonAsync(response);
        return ok;
    }

    // ── Triage business logic ────────────────────────────────────────────────────
    private static string DetermineTriageAnswer(TriageRequest input, string prediction)
    {
        if (string.Equals(input.ClientReason, "Assessment for work", StringComparison.OrdinalIgnoreCase))
            return "Refer to closest hearing centre";

        if (string.Equals(input.ClientHa, "Yes, currently", StringComparison.OrdinalIgnoreCase))
            return "Long assessment";

        if (string.Equals(input.ClientReason, "GP / Medical Referral", StringComparison.OrdinalIgnoreCase)
            || string.Equals(input.ClientSource, "GP / Specialist Referral", StringComparison.OrdinalIgnoreCase))
            return "Short assessment";

        return DetermineTriageFromModel(prediction, input.ClientFunding);
    }

    private static string DetermineTriageFromModel(string prediction, string funding)
    {
        bool isVoucher = string.Equals(funding, "Voucher", StringComparison.OrdinalIgnoreCase);

        return prediction switch
        {
            "High" => "Long assessment",
            "Med" when isVoucher => "Long assessment",
            "Med" => "Refer to screening results",   // FFS
            "Low" when isVoucher => "Short assessment",
            "Low" => "Refer to screening results",   // FFS
            _ => "Prediction error"
        };
    }

    // ── Validation ───────────────────────────────────────────────────────────────
    private static readonly HashSet<string> ValidAnswers =
        ["never", "sometimes", "often"];

    private static readonly HashSet<string> ValidSources =
    [
        "Brand and Centre", "CSC Booking", "Digital",
        "Event Booking", "GP / Specialist Referral"
    ];

    private static string? Validate(TriageRequest r)
    {
        if (r.ClientAge is <= 0 or > 130)
            return "client_age must be a positive integer.";

        foreach (var (q, name) in new[] {
            (r.Q1, "q1"), (r.Q2, "q2"), (r.Q3, "q3"), (r.Q4, "q4"), (r.Q5, "q5") })
        {
            if (!ValidAnswers.Contains(q.ToLowerInvariant()))
                return $"{name} must be one of: never, sometimes, often.";
        }

        if (!ValidSources.Contains(r.ClientSource))
            return $"client_source must be one of: {string.Join(", ", ValidSources)}.";

        if (string.IsNullOrWhiteSpace(r.ClientFunding))
            return "client_funding is required.";

        return null;
    }

    // ── Helpers ──────────────────────────────────────────────────────────────────
    private static HttpResponseData BadRequest(HttpRequestData req, string message)
    {
        var resp = req.CreateResponse(HttpStatusCode.BadRequest);
        resp.WriteString(JsonSerializer.Serialize(new { error = message }));
        resp.Headers.Add("Content-Type", "application/json");
        return resp;
    }

    private static HttpResponseData ErrorResponse(HttpRequestData req, string message)
    {
        var resp = req.CreateResponse(HttpStatusCode.InternalServerError);
        resp.WriteString(JsonSerializer.Serialize(new { error = message }));
        resp.Headers.Add("Content-Type", "application/json");
        return resp;
    }
}
