namespace ImageClassifier;

/// <summary>
/// Modelin çıktısı: tahmin edilen kategori ve her kategori için olasılık (Score).
/// Alan adları ML.NET'in ürettiği sütun adlarıyla aynı olmalıdır.
/// </summary>
public class ImagePrediction
{
    public string PredictedLabel { get; set; } = "";
    public float[] Score { get; set; } = Array.Empty<float>();
}
