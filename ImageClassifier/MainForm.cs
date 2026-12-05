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

        try
        {
            _predictor = new ImagePredictor(_modelPath);
            ShowStatus($"Model yüklendi ({_predictor.CategoryCount} kategori). Bir görüntü seçin.", false);
        }
        catch (ClassifierException ex)
        {
            ShowStatus("Model yüklenemedi! Tahmin yapılamaz.", true);
            ShowError(ex.Message);
        }
    }

    private void btnSelectImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog();
        dialog.Title = "Bir görüntü seçin";
        dialog.Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*";
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            ShowImage(dialog.FileName);
            PredictImage(dialog.FileName);
        }
        catch (ClassifierException ex)
        {
            ClearResult();
            ShowStatus("Hata: " + ex.Message.Split('\n')[0], true);
            ShowError(ex.Message);
        }
    }

    /// <summary>
    /// Resmi PictureBox'ta gösterir. Dosya kilitli kalmasın diye resim önce belleğe kopyalanır.
    /// </summary>
    private void ShowImage(string path)
    {
        ImagePredictor.CheckImageFile(path);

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
            throw new ClassifierException("Model yüklenemediği için tahmin yapılamıyor.\nModel dosyası: " + _modelPath);

        PredictionResult result = _predictor.Predict(path);
        lblPrediction.Text = "Tahmin: " + result.Category;
        lblConfidence.Text = $"Güven: %{result.Confidence * 100:0.0}";

        // Tüm kategoriler, en olasıdan en az olasıya
        lvScores.Items.Clear();
        foreach (var score in result.AllScores)
        {
            var item = new ListViewItem(score.Category);
            item.SubItems.Add($"%{score.Probability * 100:0.0}");
            lvScores.Items.Add(item);
        }
        lvScores.Items[0].Font = new Font(lvScores.Font, FontStyle.Bold);

        ShowStatus("Tahmin tamamlandı: " + Path.GetFileName(path), false);
    }

    private void ClearResult()
    {
        picImage.Image?.Dispose();
        picImage.Image = null;
        lblFile.Text = "Henüz görüntü seçilmedi.";
        lblPrediction.Text = "Tahmin: -";
        lblConfidence.Text = "Güven: -";
        lvScores.Items.Clear();
    }

    private void ShowStatus(string text, bool isError)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = isError ? Color.Firebrick : SystemColors.ControlText;
    }

    private void ShowError(string message)
    {
        MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
