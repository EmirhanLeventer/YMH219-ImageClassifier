namespace ImageClassifier;

/// <summary>
/// Ana pencere: solda seçilen görüntü, sağda tahmin sonucu ve tahmin geçmişi.
/// </summary>
public partial class MainForm : Form
{
    private static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".bmp" };

    private readonly string _modelPath = Path.Combine(AppContext.BaseDirectory, "Model", "model.zip");
    private ImagePredictor? _predictor;

    // Bu oturumda yapılan tüm tahminler (tek tek ve klasörden)
    private readonly List<PredictionResult> _history = new List<PredictionResult>();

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
        UpdateButtons();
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
            PredictionResult result = GetPredictor().Predict(dialog.FileName);
            ShowResult(result);
            AddToHistory(result);
            ShowStatus("Tahmin tamamlandı: " + Path.GetFileName(dialog.FileName), false);
        }
        catch (ClassifierException ex)
        {
            ClearResult();
            ShowStatus("Hata: " + ex.Message.Split('\n')[0], true);
            ShowError(ex.Message);
        }
        UpdateButtons();
    }

    /// <summary>
    /// Seçilen klasördeki tüm resimleri sırayla tahmin eder; açılamayan dosyalar atlanır.
    /// </summary>
    private void btnPredictFolder_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog();
        dialog.Description = "Tahmin edilecek resimlerin bulunduğu klasörü seçin";
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        string[] files = Directory.GetFiles(dialog.SelectedPath)
            .Where(f => ImageExtensions.Contains(Path.GetExtension(f).ToLower()))
            .OrderBy(f => f)
            .ToArray();

        if (files.Length == 0)
        {
            ShowError("Seçilen klasörde resim dosyası (jpg, png, bmp) bulunamadı.");
            return;
        }

        ImagePredictor predictor;
        try
        {
            predictor = GetPredictor();
        }
        catch (ClassifierException ex)
        {
            ShowError(ex.Message);
            return;
        }

        int done = 0, skipped = 0;
        Cursor = Cursors.WaitCursor;
        foreach (string file in files)
        {
            ShowStatus($"Tahmin ediliyor... ({done + skipped + 1}/{files.Length}) {Path.GetFileName(file)}", false);
            Refresh();
            try
            {
                AddToHistory(predictor.Predict(file));
                done++;
            }
            catch (ClassifierException)
            {
                skipped++;   // bozuk/okunamayan dosya: atla, diğerlerine devam et
            }
        }
        Cursor = Cursors.Default;

        string message = $"Klasör tahmini bitti: {done} resim tahmin edildi";
        if (skipped > 0)
            message += $", {skipped} dosya açılamadığı için atlandı";
        ShowStatus(message + ". Ayrıntı için listeden bir satır seçin.", skipped > 0);
        UpdateButtons();
    }

    private void btnSaveResults_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog();
        dialog.Title = "Tahmin sonuçlarını kaydet";
        dialog.Filter = "CSV dosyası (*.csv)|*.csv";
        dialog.FileName = $"tahminler_{DateTime.Now:yyyyMMdd_HHmm}.csv";
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            ResultFileWriter.Save(dialog.FileName, _history);
            ShowStatus($"{_history.Count} sonuç kaydedildi: {dialog.FileName}", false);
        }
        catch (ClassifierException ex)
        {
            ShowStatus("Hata: sonuçlar kaydedilemedi.", true);
            ShowError(ex.Message);
        }
    }

    /// <summary>Geçmişten bir satır seçilince o resim ve tüm olasılıkları tekrar gösterilir.</summary>
    private void lvHistory_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lvHistory.SelectedItems.Count == 0)
            return;

        var result = (PredictionResult)lvHistory.SelectedItems[0].Tag!;
        try
        {
            ShowImage(result.FilePath);
        }
        catch (ClassifierException)
        {
            picImage.Image = null;   // dosya bu arada silinmiş olabilir; sonucu yine göster
            lblFile.Text = result.FilePath + " (dosya artık açılamıyor)";
        }
        ShowResult(result);
    }

    private ImagePredictor GetPredictor()
    {
        if (_predictor == null)
            throw new ClassifierException("Model yüklenemediği için tahmin yapılamıyor.\nModel dosyası: " + _modelPath);
        return _predictor;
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

    private void ShowResult(PredictionResult result)
    {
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
    }

    private void AddToHistory(PredictionResult result)
    {
        _history.Add(result);

        var item = new ListViewItem(Path.GetFileName(result.FilePath));
        item.SubItems.Add(result.Category);
        item.SubItems.Add($"%{result.Confidence * 100:0}");
        item.Tag = result;
        lvHistory.Items.Add(item);
        item.EnsureVisible();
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

    private void UpdateButtons()
    {
        btnSelectImage.Enabled = _predictor != null;
        btnPredictFolder.Enabled = _predictor != null;
        btnSaveResults.Enabled = _history.Count > 0;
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
