# YMH219 — ML.NET ile Görüntü Sınıflandırma

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. **ML.NET** ile eğitilmiş bir model kullanarak,
kullanıcının seçtiği bir çiçek fotoğrafının hangi türe ait olduğunu tahmin eden bir Windows Forms uygulaması.
Seçilen görüntü ekranda gösterilir; tahmin edilen kategori, **güven yüzdesi** ve tüm kategorilerin olasılıkları listelenir.

Kategoriler (5): **Ayçiçeği, Gül, Karahindiba, Lale, Papatya**

## Kullanılan Teknolojiler ve NuGet Paketleri

- **C# / .NET 8** (`net8.0-windows`), **Windows Forms**
- **Microsoft.ML** 6.0.0: ML.NET makine öğrenmesi kütüphanesi (model yükleme, `PredictionEngine` ile tahmin)
- **Microsoft.ML.Vision** 6.0.0: görüntü sınıflandırma eğitmeni (`ImageClassificationTrainer`, transfer learning)
- **Microsoft.ML.ImageAnalytics** 6.0.0: resim dosyalarını modele vermek için (`LoadRawImageBytes`)
- **SciSharp.TensorFlow.Redist** 2.16.0: Microsoft.ML.Vision'ın arka planda kullandığı TensorFlow kütüphanesi

## Veri Seti ve Eğitim

| Bilgi | Değer |
|-------|-------|
| Veri seti | TensorFlow [flower_photos](https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz) setinin küçük bir bölümü (lisans: CC BY 2.0, fotoğraf sahipleri `Dataset/KAYNAK.txt`'de) |
| Kategori sayısı | 5 |
| Resim sayısı | Kategori başına 80, toplam 400 (uzun kenarı 256 piksele küçültüldü) |
| Eğitim / test ayrımı | %80 eğitim, %20 test (`TrainTestSplit`, seed = 1) |
| Yöntem | Kodla eğitim: ML.NET `ImageClassificationTrainer`, hazır **MobileNetV2** modeli üzerine transfer learning, 30 epoch |
| Eğitim ortamı | **CPU** (Intel Core i5-12600HX), GPU kullanılmadı; eğitim yaklaşık 10 saniye sürdü |
| Test doğruluğu | **%88,5** (modelin eğitimde görmediği 87 resim) |
| Model dosyası | `ImageClassifier/Model/model.zip` (yaklaşık 22 MB, depoda) |

Ayrıca `TestImages/` klasöründeki, eğitimde kullanılmayan 25 resimden **23'ü doğru** tahmin edildi.

Modeli yeniden eğitmek için (isteğe bağlı; ilk çalıştırmada hazır MobileNetV2 dosyası internetten indirilir):

```bash
dotnet run --project ImageClassifier.Training
```

Program `Dataset/<kategori>/` klasörlerindeki resimleri okur, test doğruluğunu ve karışıklık tablosunu yazdırır,
modeli `ImageClassifier/Model/model.zip` olarak kaydeder.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11 (64 bit) ve [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project ImageClassifier
```

Visual Studio 2022 ile: `ImageClassifier.sln` → başlangıç projesi **ImageClassifier** → **F5**.
NuGet paketleri ilk derlemede otomatik indirilir. Eğitilmiş model depoda olduğu için uygulamayı çalıştırmak için
yeniden eğitim gerekmez.

**Kullanım:**
1. **Görüntü Seç...** ile bir resim açın (deneme için `TestImages/` klasöründeki resimler kullanılabilir).
2. Sağda tahmin edilen tür, güven yüzdesi ve tüm türlerin olasılıkları görünür.
3. **Klasörü Tahmin Et...** ile bir klasördeki tüm resimler sırayla tahmin edilir ve geçmiş listesine eklenir;
   listeden bir satır seçilince o resim ve sonucu tekrar gösterilir.
4. **Sonuçları Kaydet...** ile tüm tahminler `.csv` dosyasına kaydedilir.

## Temel Özellikler

- Görüntü seçme (jpg, png, bmp) ve **PictureBox**'ta gösterme
- Tahmin edilen kategori ve **güven skoru** (olasılık yüzdesi)
- **Tüm kategorilerin olasılıkları** (en olasıdan en aza sıralı)
- **Klasördeki tüm resimleri toplu tahmin etme**; açılamayan dosyalar atlanır ve sayısı bildirilir
- **Tahmin geçmişi** listesi ve sonuçları **.csv dosyasına kaydetme** (Excel'de açılabilir)
- **Hata yönetimi:** model dosyası yoksa veya bozuksa, seçilen dosya bulunamazsa veya geçerli bir resim değilse,
  sonuç dosyası kaydedilemezse uygulama kapanmaz; anlaşılır bir hata mesajı ve durum çubuğunda bilgi gösterilir

## Ekran Görüntüleri

**Tek resim tahmini**
![Tek resim tahmini](screenshots/1_tek_resim_tahmini.png)

**Klasör tahmini ve geçmişten seçilen sonuç**
![Klasör tahmini](screenshots/2_klasor_tahmini.png)

## Proje Yapısı (Nesne Tabanlı Tasarım)

| Dosya | Sorumluluk |
|-------|------------|
| `ImageClassifier/MainForm.cs` | Arayüz: butonlar, resmi gösterme, sonuçları ve geçmişi listeleme, hata mesajları |
| `ImageClassifier/ImagePredictor.cs` | Modeli yükler, resmin kategorisini ve olasılıklarını tahmin eder, resim dosyasını kontrol eder |
| `ImageClassifier/PredictionResult.cs` | Bir tahmin sonucu: dosya, kategori, güven, tüm olasılıklar |
| `ImageClassifier/ImageData.cs` / `ImagePrediction.cs` | Modelin giriş (resim yolu, etiket) ve çıkış (tahmin, skorlar) sınıfları |
| `ImageClassifier/ResultFileWriter.cs` | Sonuçları .csv dosyasına yazar |
| `ImageClassifier/ClassifierException.cs` | Kullanıcıya gösterilecek anlaşılır hata türü |
| `ImageClassifier.Training/Program.cs` | Modeli eğiten konsol programı |
| `Dataset/` | Eğitim resimleri (her alt klasör bir kategori) |
| `TestImages/` | Eğitimde kullanılmayan deneme resimleri |

## Bilinen Sınırlamalar / Geliştirme Notları

- Model yalnızca bu 5 çiçek türünü tanır; başka bir şeyin fotoğrafı verilse de bu 5 türden birini söyler.
- Veri seti küçük olduğu için model bazen yanılır: denemede bir ayçiçeği resmi **Lale**, bir lale resmi **Papatya**
  olarak tahmin edildi. Test setinde en çok karışan, bazı papatya resimlerinin lale sanılmasıydı.
- Güven yüzdesi modelin kendi olasılığıdır, tahminin kesin doğru olduğu anlamına gelmez.
- TensorFlow kütüphanesi yalnızca **64 bit Windows**'ta çalışır.
- Geliştirme fikri: kategori başına daha fazla resimle eğitmek doğruluğu artırır; GPU ile eğitim de mümkündür.

## Öğrenci

- **Ad Soyad:** Emirhan LEVENTER
- **Öğrenci No:** 250542004
