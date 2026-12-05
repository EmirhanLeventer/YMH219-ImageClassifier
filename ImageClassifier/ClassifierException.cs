namespace ImageClassifier;

/// <summary>
/// Kullanıcıya gösterilecek anlaşılır hata (model bulunamadı, resim açılamadı vb.).
/// </summary>
public class ClassifierException : Exception
{
    public ClassifierException(string message) : base(message)
    {
    }

    public ClassifierException(string message, Exception inner) : base(message, inner)
    {
    }
}
