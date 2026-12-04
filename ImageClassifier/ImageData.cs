namespace ImageClassifier;

/// <summary>
/// Modele verilen bir satır: resim dosyasının yolu ve (eğitimde) hangi kategoriye ait olduğu.
/// Tahmin yaparken Label boş bırakılır.
/// </summary>
public class ImageData
{
    public string ImagePath { get; set; } = "";
    public string Label { get; set; } = "";
}
