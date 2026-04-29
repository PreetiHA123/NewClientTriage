namespace NewClientTriageFunction.Helpers;

/// <summary>
/// Ports the Python transform_input() function exactly.
/// Produces a 26-element float32 feature vector for the ONNX model.
/// </summary>
public static class FeatureTransformer
{
    // Index 0  : Client.Age
    // Index 1  : Client.HNS.never
    // Index 2  : Client.HNS.sometimes
    // Index 3  : Client.HNS.often
    // Index 4  : Client.HNS.score
    // Index 5  : Age_Class  (age > 55 → 1)
    // Index 6-8 : q1  Never / Often / Sometimes
    // Index 9-11: q2  Never / Often / Sometimes
    // Index 12-14: q3  Never / Often / Sometimes
    // Index 15-17: q4  Never / Often / Sometimes
    // Index 18-20: q5  Never / Often / Sometimes
    // Index 21: Source_Brand and Centre
    // Index 22: Source_CSC Booking
    // Index 23: Source_Digital
    // Index 24: Source_Event Booking
    // Index 25: Source_GP / Specialist Referral

    private static readonly Dictionary<string, int> ScoreMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["never"] = 0,
        ["sometimes"] = 2,
        ["often"] = 4
    };

    private static readonly Dictionary<string, int> SourceIndexMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Brand and Centre"] = 21,
        ["CSC Booking"] = 22,
        ["Digital"] = 23,
        ["Event Booking"] = 24,
        ["GP / Specialist Referral"] = 25
    };

    public static float[] Transform(int clientAge, string[] hearingAnswers, string clientSource)
    {
        var features = new float[26];

        features[0] = clientAge;
        features[5] = clientAge > 55 ? 1f : 0f;

        features[4] = hearingAnswers.Sum(a => ScoreMap.GetValueOrDefault(a, 0));
        features[1] = hearingAnswers.Count(a => string.Equals(a, "never", StringComparison.OrdinalIgnoreCase));
        features[2] = hearingAnswers.Count(a => string.Equals(a, "sometimes", StringComparison.OrdinalIgnoreCase));
        features[3] = hearingAnswers.Count(a => string.Equals(a, "often", StringComparison.OrdinalIgnoreCase));

        for (int i = 0; i < hearingAnswers.Length; i++)
        {
            var answer = hearingAnswers[i].ToLowerInvariant();
            int baseIndex = 6 + 3 * i;
            if (answer == "never")
                features[baseIndex] = 1f;
            else if (answer == "often")
                features[baseIndex + 1] = 1f;
            else if (answer == "sometimes")
                features[baseIndex + 2] = 1f;
        }

        if (SourceIndexMap.TryGetValue(clientSource, out int sourceIdx))
            features[sourceIdx] = 1f;

        return features;
    }

    public static int ComputeTotalScore(string[] hearingAnswers) =>
        hearingAnswers.Sum(a => ScoreMap.GetValueOrDefault(a, 0));
}
