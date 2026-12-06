namespace ImageClassifier;

/// <summary>
/// Bir resim için tahmin sonucu: en olası kategori, güveni ve tüm kategorilerin olasılıkları.
/// </summary>
public class PredictionResult
{
    public string FilePath { get; }
    public string Category { get; }
    public float Confidence { get; }
    public DateTime PredictedAt { get; } = DateTime.Now;

    /// <summary>Tüm kategoriler, olasılığı büyükten küçüğe sıralı.</summary>
    public List<(string Category, float Probability)> AllScores { get; }

    public PredictionResult(string filePath, List<(string Category, float Probability)> allScores)
    {
        FilePath = filePath;
        AllScores = allScores.OrderByDescending(s => s.Probability).ToList();
        Category = AllScores[0].Category;
        Confidence = AllScores[0].Probability;
    }
}
