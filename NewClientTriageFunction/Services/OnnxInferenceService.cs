using Microsoft.Extensions.Logging;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace NewClientTriageFunction.Services;

/// <summary>
/// Singleton service that loads the ONNX model once and runs inference.
/// The model was converted from the sklearn AdaBoost pickle via convert_model.py.
/// Output label is one of: High | Med | Low
/// </summary>
public sealed class OnnxInferenceService : IDisposable
{
    private readonly InferenceSession _session;
    private readonly string _inputName;
    private readonly ILogger<OnnxInferenceService> _logger;

    public OnnxInferenceService(ILogger<OnnxInferenceService> logger)
    {
        _logger = logger;

        var modelPath = Environment.GetEnvironmentVariable("OnnxModelPath")
            ?? Path.Combine(AppContext.BaseDirectory, "Models", "best_adaboost_model.onnx");

        if (!File.Exists(modelPath))
            throw new FileNotFoundException($"ONNX model not found at: {modelPath}");

        _session = new InferenceSession(modelPath);
        _inputName = _session.InputMetadata.Keys.First();

        _logger.LogInformation("ONNX model loaded. Input: {Input}, Outputs: {Outputs}",
            _inputName, string.Join(", ", _session.OutputMetadata.Keys));
    }

    /// <summary>
    /// Runs the model with the 26-feature vector and returns the predicted label (High | Med | Low).
    /// </summary>
    public string Predict(float[] features)
    {
        var tensor = new DenseTensor<float>(features, [1, 26]);
        using var inputs = new DisposableList<NamedOnnxValue>
        {
            NamedOnnxValue.CreateFromTensor(_inputName, tensor)
        };

        using var results = _session.Run(inputs);

        // skl2onnx outputs: "label" (string[]) and "probabilities" (sequence of maps)
        var labelValue = results.FirstOrDefault(r => r.Name == "label")
            ?? results.FirstOrDefault(r => r.Name == "output_label")
            ?? results.First();

        var label = labelValue.AsEnumerable<string>().First();
        _logger.LogInformation("ONNX prediction: {Label}", label);
        return label;
    }

    public void Dispose() => _session.Dispose();
}
