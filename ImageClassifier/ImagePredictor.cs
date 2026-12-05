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

    /// <summary>Model dosyası yoksa veya okunamazsa ClassifierException fırlatır.</summary>
    public ImagePredictor(string modelPath)
    {
        if (!File.Exists(modelPath))
            throw new ClassifierException("Model dosyası bulunamadı:\n" + modelPath);

        try
        {
            var mlContext = new MLContext();
            ITransformer model = mlContext.Model.Load(modelPath, out _);
            _engine = mlContext.Model.CreatePredictionEngine<ImageData, ImagePrediction>(model);
        }
        catch (Exception ex)
        {
            throw new ClassifierException("Model dosyası okunamadı (dosya bozuk olabilir):\n" + modelPath, ex);
        }

        // Score dizisindeki her sayının hangi kategoriye ait olduğu modelin içinde saklı
        VBuffer<ReadOnlyMemory<char>> names = default;
        _engine.OutputSchema["Score"].GetSlotNames(ref names);
        _labels = names.DenseValues().Select(n => n.ToString()).ToArray();
    }

    /// <summary>Dosya yoksa, resim değilse veya tahmin yapılamazsa ClassifierException fırlatır.</summary>
    public PredictionResult Predict(string imagePath)
    {
        CheckImageFile(imagePath);

        ImagePrediction prediction;
        try
        {
            prediction = _engine.Predict(new ImageData { ImagePath = imagePath });
        }
        catch (Exception ex)
        {
            throw new ClassifierException("Bu görüntü için tahmin yapılamadı:\n" + Path.GetFileName(imagePath), ex);
        }

        var scores = new List<(string, float)>();
        for (int i = 0; i < _labels.Length; i++)
            scores.Add((GetDisplayName(_labels[i]), prediction.Score[i]));

        return new PredictionResult(imagePath, scores);
    }

    /// <summary>
    /// Dosyanın var olduğunu ve gerçekten açılabilen bir resim olduğunu kontrol eder.
    /// (Uzantısı .jpg olan ama içi bozuk dosyalar da burada yakalanır.)
    /// </summary>
    public static void CheckImageFile(string path)
    {
        if (!File.Exists(path))
            throw new ClassifierException("Dosya bulunamadı:\n" + path);

        try
        {
            using var stream = File.OpenRead(path);
            using var image = Image.FromStream(stream);
        }
        catch (Exception ex)
        {
            throw new ClassifierException("Dosya geçerli bir resim değil veya bozuk:\n" + Path.GetFileName(path), ex);
        }
    }

    public static string GetDisplayName(string label)
    {
        return DisplayNames.TryGetValue(label, out string? name) ? name : label;
    }
}
