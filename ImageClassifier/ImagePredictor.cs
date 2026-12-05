using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier;

/// <summary>
/// Eğitilmiş ML.NET modelini (Model/model.zip) yükler ve seçilen resmin kategorisini tahmin eder.
/// </summary>
public class ImagePredictor
{
    // Klasör adları (etiketler) Türkçe karakter içermiyor; ekranda düzgün adlarıyla gösterilir
    private static readonly Dictionary<string, string> DisplayNames = new Dictionary<string, string>
    {
        { "aycicegi", "Ayçiçeği" },
        { "gul", "Gül" },
        { "karahindiba", "Karahindiba" },
        { "lale", "Lale" },
        { "papatya", "Papatya" }
    };

    private readonly PredictionEngine<ImageData, ImagePrediction> _engine;
    private readonly string[] _labels;

    public int CategoryCount => _labels.Length;

    public ImagePredictor(string modelPath)
    {
        var mlContext = new MLContext();
        ITransformer model = mlContext.Model.Load(modelPath, out _);
        _engine = mlContext.Model.CreatePredictionEngine<ImageData, ImagePrediction>(model);

        // Score dizisindeki her sayının hangi kategoriye ait olduğu modelin içinde saklı
        VBuffer<ReadOnlyMemory<char>> names = default;
        _engine.OutputSchema["Score"].GetSlotNames(ref names);
        _labels = names.DenseValues().Select(n => n.ToString()).ToArray();
    }

    public PredictionResult Predict(string imagePath)
    {
        ImagePrediction prediction = _engine.Predict(new ImageData { ImagePath = imagePath });

        var scores = new List<(string, float)>();
        for (int i = 0; i < _labels.Length; i++)
            scores.Add((GetDisplayName(_labels[i]), prediction.Score[i]));

        return new PredictionResult(imagePath, scores);
    }

    public static string GetDisplayName(string label)
    {
        return DisplayNames.TryGetValue(label, out string? name) ? name : label;
    }
}
