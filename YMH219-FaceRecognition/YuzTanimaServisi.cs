using OpenCvSharp;
using OpenCvSharp.Face;
using System.IO;

namespace YMH219_FaceRecognition
{
    public sealed class TanimaSonucu
    {
        public Rect[] Yuzler { get; set; } = [];
        public string Etiket { get; set; } = "Yüz Algılanmadı";
        public double? GuvenSkoru { get; set; }
    }

    public sealed class YuzTanimaServisi : IDisposable
    {
        private readonly CascadeClassifier _cascade;
        private readonly LBPHFaceRecognizer _recognizer;
        private readonly Dictionary<int, string> _etiketler = new();
        private bool _egitildi;

        public YuzTanimaServisi(string? cascadeYolu = null)
        {
            string yol = cascadeYolu ?? Path.Combine(AppContext.BaseDirectory, "models", "haarcascade_frontalface_default.xml");
            if (!File.Exists(yol))
                throw new FileNotFoundException($"Model dosyası bulunamadı: {yol}", yol);

            _cascade = new CascadeClassifier(yol);
            if (_cascade.Empty())
                throw new InvalidOperationException("Haar Cascade modeli yüklenemedi.");

            _recognizer = LBPHFaceRecognizer.Create();
        }

        public void Egit(IEnumerable<(int EtiketId, string EtiketAdi, string GorselYolu)> ornekler)
        {
            List<Mat> goruntuler = [];
            List<int> etiketIdleri = [];

            foreach (var (id, ad, gorselYolu) in ornekler)
            {
                if (!File.Exists(gorselYolu))
                    continue;

                using Mat gri = Cv2.ImRead(gorselYolu, ImreadModes.Grayscale);
                if (gri.Empty())
                    continue;

                Rect[] yuzler = _cascade.DetectMultiScale(gri, 1.1, 4, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(60, 60));
                Mat kirpilmis = yuzler.Length > 0 ? new Mat(gri, yuzler[0]) : gri.Clone();
                Cv2.Resize(kirpilmis, kirpilmis, new OpenCvSharp.Size(160, 160));

                goruntuler.Add(kirpilmis);
                etiketIdleri.Add(id);
                _etiketler[id] = ad;
            }

            if (goruntuler.Count < 2 || _etiketler.Count < 2)
                throw new InvalidOperationException("Tanıma eğitimi için en az 2 farklı örnek/sınıf görüntü gereklidir.");

            _recognizer.Train(goruntuler, etiketIdleri);
            _egitildi = true;

            foreach (Mat m in goruntuler)
                m.Dispose();
        }

        public TanimaSonucu AnalizEt(Mat kare)
        {
            if (kare.Empty())
                throw new ArgumentException("Boş görüntü karesi işlenemez.", nameof(kare));

            using Mat gri = new();
            Cv2.CvtColor(kare, gri, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gri, gri);

            Rect[] yuzler = _cascade.DetectMultiScale(gri, 1.1, 4, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(60, 60));
            if (yuzler.Length == 0)
                return new TanimaSonucu { Yuzler = [], Etiket = "Yüz Algılanmadı", GuvenSkoru = null };

            if (!_egitildi)
                return new TanimaSonucu { Yuzler = yuzler, Etiket = "Yüz Algılandı (Eğitim Bekleniyor)", GuvenSkoru = null };

            using Mat yuzGri = new(gri, yuzler[0]);
            using Mat boyutlu = new();
            Cv2.Resize(yuzGri, boyutlu, new OpenCvSharp.Size(160, 160));

            _recognizer.Predict(boyutlu, out int label, out double confidence);
            string ad = _etiketler.TryGetValue(label, out string? bulunan) ? bulunan : $"Kişi #{label}";

            return new TanimaSonucu
            {
                Yuzler = yuzler,
                Etiket = ad,
                GuvenSkoru = confidence
            };
        }

        public void Dispose()
        {
            _recognizer.Dispose();
            _cascade.Dispose();
        }
    }
}