namespace ImageClassifier;

/// <summary>
/// Ana pencere: solda seçilen görüntü, sağda tahmin sonucu.
/// </summary>
public partial class MainForm : Form
{
    private readonly string _modelPath = Path.Combine(AppContext.BaseDirectory, "Model", "model.zip");
    private ImagePredictor? _predictor;

    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        lblStatus.Text = "Model yükleniyor...";
        Refresh();

        _predictor = new ImagePredictor(_modelPath);
        lblStatus.Text = $"Model yüklendi ({_predictor.CategoryCount} kategori). Bir görüntü seçin.";
    }

    private void btnSelectImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog();
        dialog.Title = "Bir görüntü seçin";
        dialog.Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*";
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        ShowImage(dialog.FileName);
        PredictImage(dialog.FileName);
    }

    /// <summary>
    /// Resmi PictureBox'ta gösterir. Dosya kilitli kalmasın diye resim önce belleğe kopyalanır.
    /// </summary>
    private void ShowImage(string path)
    {
        using (var stream = File.OpenRead(path))
        using (var image = Image.FromStream(stream))
        {
            picImage.Image?.Dispose();
            picImage.Image = new Bitmap(image);
        }

        lblFile.Text = path;
    }

    private void PredictImage(string path)
    {
        if (_predictor == null)
            return;

        PredictionResult result = _predictor.Predict(path);
        lblPrediction.Text = "Tahmin: " + result.Category;
        lblConfidence.Text = $"Güven: %{result.Confidence * 100:0.0}";
        lblStatus.Text = "Tahmin tamamlandı: " + Path.GetFileName(path);
    }
}
