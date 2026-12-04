namespace ImageClassifier;

/// <summary>
/// Ana pencere: solda seçilen görüntü, sağda tahmin sonucu.
/// </summary>
public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    private void btnSelectImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog();
        dialog.Title = "Bir görüntü seçin";
        dialog.Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*";
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        ShowImage(dialog.FileName);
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
        lblStatus.Text = "Görüntü yüklendi: " + Path.GetFileName(path);
    }
}
