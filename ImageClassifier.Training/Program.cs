using ImageClassifier;
using Microsoft.ML;
using Microsoft.ML.Vision;

// Modeli eğiten küçük konsol programı. Çalıştırma (depo klasöründe):
//   dotnet run --project ImageClassifier.Training
// Dataset/<kategori>/*.jpg resimlerini okur, modeli eğitir ve ImageClassifier/Model/model.zip olarak kaydeder.

string repoDir = FindRepoFolder();
string datasetDir = Path.Combine(repoDir, "Dataset");
string modelPath = Path.Combine(repoDir, "ImageClassifier", "Model", "model.zip");

List<ImageData> images = LoadImages(datasetDir);
Console.WriteLine($"{images.Count} resim, {images.Select(i => i.Label).Distinct().Count()} kategori bulundu.");

var mlContext = new MLContext(seed: 1);
IDataView data = mlContext.Data.ShuffleRows(mlContext.Data.LoadFromEnumerable(images), seed: 1);

// Resimlerin %80'i eğitim, %20'si test için ayrılır
var split = mlContext.Data.TrainTestSplit(data, testFraction: 0.2, seed: 1);

var options = new ImageClassificationTrainer.Options
{
    FeatureColumnName = "Image",
    LabelColumnName = "LabelAsKey",
    Arch = ImageClassificationTrainer.Architecture.MobilenetV2,   // küçük ve hızlı hazır model
    Epoch = 30,
    BatchSize = 10,
    LearningRate = 0.01f,
    // TensorFlow geçici dosyaları Türkçe karakterli klasörde sorun çıkarmasın diye TEMP'e yazılır
    WorkspacePath = Path.Combine(Path.GetTempPath(), "YMH219-ImageClassifier-egitim"),
    MetricsCallback = metrics => Console.WriteLine(metrics)
};

var pipeline = mlContext.Transforms.Conversion.MapValueToKey("LabelAsKey", "Label")
    .Append(mlContext.Transforms.LoadRawImageBytes("Image", null, "ImagePath"))
    .Append(mlContext.MulticlassClassification.Trainers.ImageClassification(options))
    .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

Console.WriteLine("Eğitim başladı (CPU)...");
var watch = System.Diagnostics.Stopwatch.StartNew();
ITransformer model = pipeline.Fit(split.TrainSet);
watch.Stop();
Console.WriteLine($"Eğitim süresi: {watch.Elapsed.TotalSeconds:0} sn");

// Modelin hiç görmediği test resimleriyle başarı ölçülür
var metricsResult = mlContext.MulticlassClassification.Evaluate(model.Transform(split.TestSet), labelColumnName: "LabelAsKey");
Console.WriteLine($"Test doğruluğu: %{metricsResult.MicroAccuracy * 100:0.0}");
Console.WriteLine(metricsResult.ConfusionMatrix.GetFormattedConfusionTable());

Directory.CreateDirectory(Path.GetDirectoryName(modelPath)!);
mlContext.Model.Save(model, split.TrainSet.Schema, modelPath);
Console.WriteLine("Model kaydedildi: " + modelPath);

// Dataset klasöründeki her alt klasör bir kategoridir; klasör adı etiket olarak kullanılır
static List<ImageData> LoadImages(string folder)
{
    var list = new List<ImageData>();
    foreach (string categoryDir in Directory.GetDirectories(folder))
    {
        string label = Path.GetFileName(categoryDir);
        foreach (string file in Directory.GetFiles(categoryDir, "*.jpg"))
            list.Add(new ImageData { ImagePath = file, Label = label });
    }
    return list;
}

// Program bin klasöründen çalıştığı için .sln dosyasını bulana kadar yukarı çıkılır
static string FindRepoFolder()
{
    string? dir = AppContext.BaseDirectory;
    while (dir != null && !File.Exists(Path.Combine(dir, "ImageClassifier.sln")))
        dir = Path.GetDirectoryName(dir);
    return dir ?? throw new DirectoryNotFoundException("ImageClassifier.sln bulunamadı.");
}
