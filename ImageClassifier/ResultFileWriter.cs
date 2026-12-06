using System.Text;

namespace ImageClassifier;

/// <summary>
/// Tahmin sonuçlarını Excel'de de açılabilen bir .csv dosyasına yazar.
/// </summary>
public static class ResultFileWriter
{
    public static void Save(string path, List<PredictionResult> results)
    {
        var lines = new List<string> { "Dosya;Tahmin;Guven (%);Tahmin Zamani" };
        foreach (PredictionResult r in results)
            lines.Add($"{Path.GetFileName(r.FilePath)};{r.Category};{r.Confidence * 100:0.0};{r.PredictedAt:dd.MM.yyyy HH:mm:ss}");

        try
        {
            // UTF-8 (BOM'lu) yazılır ki Excel Türkçe harfleri doğru göstersin
            File.WriteAllLines(path, lines, new UTF8Encoding(true));
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            throw new ClassifierException("Sonuç dosyası kaydedilemedi:\n" + ex.Message, ex);
        }
    }
}
