<<<<<<< HEAD
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System.IO;

=======
>>>>>>> c3495a4e63556bb1d2e18729aad0868a1e9b6ce5
namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
<<<<<<< HEAD
        private PictureBox _pbGoruntu = null!;
        private Button _btnKamera = null!;
        private Button _btnGoruntuSec = null!;
        private Button _btnOrnekEgit = null!;
        private Label _lblDurum = null!;
        private Label _lblSonuc = null!;
        private System.Windows.Forms.Timer _kameraTimer = null!;

        private YuzTanimaServisi? _servis;
        private VideoCapture? _kamera;
        private bool _kameraCalisiyor;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            ServisiBaslat();
        }

        private void ArayuzuOlustur()
        {
            Text = "YMH219 - OpenCV Yüz Algılama ve Tanıma";
            ClientSize = new System.Drawing.Size(960, 680);

            var ustPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(10)
            };

            _btnKamera = new Button { Text = "Kamera Başlat", Width = 130, Height = 36, Left = 10, Top = 10 };
            _btnGoruntuSec = new Button { Text = "Görüntü Seç", Width = 130, Height = 36, Left = 150, Top = 10 };
            _btnOrnekEgit = new Button { Text = "Örnekleri Eğit", Width = 130, Height = 36, Left = 290, Top = 10 };

            _btnKamera.Click += BtnKamera_Click;
            _btnGoruntuSec.Click += BtnGoruntuSec_Click;
            _btnOrnekEgit.Click += BtnOrnekEgit_Click;

            ustPanel.Controls.AddRange([_btnKamera, _btnGoruntuSec, _btnOrnekEgit]);

            _pbGoruntu = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = System.Drawing.Color.Black
            };

            var altPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                Padding = new Padding(12)
            };

            _lblDurum = new Label { Text = "Durum: Hazır", Dock = DockStyle.Top, Height = 20 };
            _lblSonuc = new Label { Text = "Etiket / Güven Skoru: -", Dock = DockStyle.Bottom, Height = 24 };

            altPanel.Controls.Add(_lblSonuc);
            altPanel.Controls.Add(_lblDurum);

            Controls.Add(_pbGoruntu);
            Controls.Add(altPanel);
            Controls.Add(ustPanel);

            _kameraTimer = new System.Windows.Forms.Timer { Interval = 40 };
            _kameraTimer.Tick += KameraTimer_Tick;
        }

        private void ServisiBaslat()
        {
            try
            {
                _servis = new YuzTanimaServisi();
                _lblDurum.Text = "Durum: Model yüklendi. Görüntü seçebilir veya kamerayı başlatabilirsin.";
            }
            catch (Exception ex)
            {
                _lblDurum.Text = "Durum: Model hatası";
                MessageBox.Show(
                    $"Yüz algılama modeli başlatılamadı:\n{ex.Message}",
                    "Model Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnKamera_Click(object? sender, EventArgs e)
        {
            if (_kameraCalisiyor)
            {
                KamerayiDurdur();
                return;
            }

            if (_servis is null)
            {
                MessageBox.Show("Önce geçerli bir model dosyası yüklenmelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _kamera = new VideoCapture(0);
                if (!_kamera.IsOpened())
                {
                    _kamera.Dispose();
                    _kamera = null;
                    MessageBox.Show("Kamera bulunamadı veya açılamadı.", "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _kameraCalisiyor = true;
                _btnKamera.Text = "Kamera Durdur";
                _lblDurum.Text = "Durum: Kamera aktif";
                _kameraTimer.Start();
            }
            catch (Exception ex)
            {
                KamerayiDurdur();
                MessageBox.Show($"Kamera başlatılırken hata oluştu:\n{ex.Message}", "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KamerayiDurdur()
        {
            _kameraTimer.Stop();
            _kameraCalisiyor = false;
            _btnKamera.Text = "Kamera Başlat";

            if (_kamera is not null)
            {
                _kamera.Release();
                _kamera.Dispose();
                _kamera = null;
            }

            _lblDurum.Text = "Durum: Kamera durduruldu";
        }

        private void KameraTimer_Tick(object? sender, EventArgs e)
        {
            if (_kamera is null || _servis is null)
                return;

            using Mat kare = new();
            if (!_kamera.Read(kare) || kare.Empty())
                return;

            KareyiIsleVeGoster(kare);
        }

        private void BtnGoruntuSec_Click(object? sender, EventArgs e)
        {
            if (_servis is null)
            {
                MessageBox.Show("Model servisi hazır değil.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using OpenFileDialog ofd = new()
            {
                Title = "Görüntü Dosyası Seç",
                Filter = "Resim Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            KamerayiDurdur();

            using Mat goruntu = Cv2.ImRead(ofd.FileName, ImreadModes.Color);
            if (goruntu.Empty())
            {
                MessageBox.Show("Seçilen görüntü dosyası okunamadı.", "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _lblDurum.Text = $"Durum: Görüntü işlendi ({Path.GetFileName(ofd.FileName)})";
            KareyiIsleVeGoster(goruntu);
        }

        private void BtnOrnekEgit_Click(object? sender, EventArgs e)
        {
            if (_servis is null)
                return;

            string ornekKlasoru = Path.Combine(AppContext.BaseDirectory, "samples");
            if (!Directory.Exists(ornekKlasoru))
            {
                Directory.CreateDirectory(ornekKlasoru);
                MessageBox.Show(
                    $"Örnek klasörü oluşturuldu:\n{ornekKlasoru}\n\nİçine en az 2 alt klasör (örneğin Kisi1 ve Kisi2 veya OrnekA ve OrnekB) ekleyip her birine yüz görseli koyduktan sonra tekrar 'Örnekleri Eğit' butonuna basabilirsin.",
                    "Örnek Küme Gerekli",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var ornekler = new List<(int EtiketId, string EtiketAdi, string GorselYolu)>();
            int idSayaci = 1;

            foreach (string altKlasor in Directory.GetDirectories(ornekKlasoru).OrderBy(p => p))
            {
                string etiketAdi = Path.GetFileName(altKlasor);
                string[] dosyalar = Directory.GetFiles(altKlasor)
                    .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                             || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                             || f.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                             || f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                    .ToArray();

                if (dosyalar.Length == 0)
                    continue;

                int mevcutId = idSayaci++;
                foreach (string dosya in dosyalar)
                    ornekler.Add((mevcutId, etiketAdi, dosya));
            }

            try
            {
                _servis.Egit(ornekler);
                _lblDurum.Text = $"Durum: {ornekler.Count} örnek ile LBPH eğitimi tamamlandı";
                MessageBox.Show("Yerel örnek küme başarıyla eğitildi.", "Eğitim Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Eğitim Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void KareyiIsleVeGoster(Mat kare)
        {
            if (_servis is null)
                return;

            using Mat cizimKaresi = kare.Clone();
            TanimaSonucu sonuc = _servis.AnalizEt(cizimKaresi);

            foreach (var yuz in sonuc.Yuzler)
            {
                Cv2.Rectangle(cizimKaresi, yuz, Scalar.LimeGreen, 2);
            }

            string skorMetni = sonuc.GuvenSkoru.HasValue
                ? $"Güven Skoru: {sonuc.GuvenSkoru.Value:F1}"
                : "Güven Skoru: -";

            _lblSonuc.Text = $"Etiket: {sonuc.Etiket}  |  {skorMetni}";

            Image? eskiResim = _pbGoruntu.Image;
            _pbGoruntu.Image = cizimKaresi.ToBitmap();
            eskiResim?.Dispose();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            KamerayiDurdur();
            _servis?.Dispose();
            _pbGoruntu.Image?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
=======
        public Form1()
        {
            InitializeComponent();
        }
    }
}
>>>>>>> c3495a4e63556bb1d2e18729aad0868a1e9b6ce5
