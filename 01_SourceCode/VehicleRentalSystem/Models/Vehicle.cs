using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// SOYUTLAMA (Abstract Class) ve KAPSÜLLEME (Encapsulation):
    /// Tüm araç türleri için ortak özellikleri ve doğrulama kurallarını barındıran soyut temel sınıf.
    /// IRentable arayüzünü uygular.
    /// </summary>
    public abstract class Vehicle : IRentable
    {
        // KAPSÜLLEME: Tüm alanlar private olarak tanımlanmış ve dışarıdan doğrudan erişime kapatılmıştır.
        private int _id;
        private string _plateNumber;
        private string _brand;
        private string _model;
        private int _year;
        private decimal _dailyRate;
        private VehicleStatus _status;

        /// <summary>
        /// Benzersiz Araç ID değeri. Sadece pozitif tam sayı kabul eder.
        /// </summary>
        public int Id
        {
            get { return _id; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Araç ID değeri 0'dan büyük olmalıdır.");
                _id = value;
            }
        }

        /// <summary>
        /// Araç Plaka Numarası. Türkiye plaka standartlarına (01-81 il kodu + 1-3 harf + 2-4 rakam) uygunluğu denetlenir.
        /// </summary>
        public string PlateNumber
        {
            get { return _plateNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Plaka alanı boş bırakılamaz!");

                string normalized = Regex.Replace(value.Trim().ToUpperInvariant(), @"\s+", " ");

                // Türk plaka formatı kontrolü: 2 rakam (il kodu) + 1-3 harf + 2-4 rakam (Örn: 34 ABC 123 veya 06 AB 1234)
                Match match = Regex.Match(normalized, @"^(\d{2})\s?([A-Z]{1,3})\s?(\d{2,4})$");
                if (!match.Success)
                {
                    throw new ArgumentException("Geçersiz plaka formatı! Lütfen geçerli bir Türkiye plakası giriniz (Örn: 34 ABC 123).");
                }

                int cityCode = int.Parse(match.Groups[1].Value);
                if (cityCode < 1 || cityCode > 81)
                {
                    throw new ArgumentException("Plaka il kodu 01 ile 81 arasında olmalıdır!");
                }

                _plateNumber = string.Format("{0:00} {1} {2}", cityCode, match.Groups[2].Value, match.Groups[3].Value);
            }
        }

        /// <summary>
        /// Araç Markası. En az 2 karakter olmalı ve yalnızca sayı/sembolden oluşmamalıdır.
        /// </summary>
        public string Brand
        {
            get { return _brand; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Araç markası boş bırakılamaz!");

                string clean = value.Trim();
                if (clean.Length < 2 || clean.Length > 40)
                    throw new ArgumentException("Araç markası 2 ile 40 karakter arasında olmalıdır!");

                // En az 2 harf içermeli ve anlamsız semboller barındırmamalıdır
                int letterCount = clean.Count(char.IsLetter);
                if (letterCount < 2 || !Regex.IsMatch(clean, @"^[a-zA-ZğüşıöçĞÜŞİÖÇ0-9\s\-]+$"))
                {
                    throw new ArgumentException("Geçersiz araç markası! Marka anlamlı harflerden oluşmalıdır (Örn: Toyota, Renault, Ford).");
                }

                _brand = clean;
            }
        }

        /// <summary>
        /// Araç Modeli. Boş olamaz, yalnızca sembolden oluşamaz (Örn: Corolla, 3008, i20, Focus).
        /// </summary>
        public string Model
        {
            get { return _model; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Araç modeli boş bırakılamaz!");

                string clean = value.Trim();
                if (clean.Length < 2 || clean.Length > 40)
                    throw new ArgumentException("Araç modeli en az 2, en fazla 40 karakter olmalıdır!");

                if (!clean.Any(char.IsLetterOrDigit) || !Regex.IsMatch(clean, @"^[a-zA-ZğüşıöçĞÜŞİÖÇ0-9\s\-\.]+$"))
                {
                    throw new ArgumentException("Geçersiz araç modeli! Model yalnızca harf/rakam içermeli ve özel sembol barındırmamalıdır (Örn: Corolla, 3008, Focus).");
                }

                // Aynı karakterin anlamsızca tekrarını engelle (Örn: "11111" veya "aaaaa")
                if (clean.Distinct().Count() < 2)
                {
                    throw new ArgumentException("Lütfen gerçekçi ve geçerli bir araç modeli giriniz (Örn: Corolla, 3008, Clio)!");
                }

                _model = clean;
            }
        }

        /// <summary>
        /// Üretim Yılı. 1990 ile içinde bulunduğumuz yıl + 1 arasında olmalıdır.
        /// </summary>
        public int Year
        {
            get { return _year; }
            set
            {
                int maxYear = DateTime.Now.Year + 1;
                if (value < 1990 || value > maxYear)
                    throw new ArgumentException(string.Format("Geçersiz üretim yılı! Üretim yılı 1990 ile {0} arasında olmalıdır.", maxYear));

                _year = value;
            }
        }

        /// <summary>
        /// Günlük Kira Ücreti (TL). Sıfırdan büyük ve mantıklı bir aralıkta olmalıdır.
        /// </summary>
        public decimal DailyRate
        {
            get { return _dailyRate; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Günlük kira ücreti 0 TL'den büyük olmalıdır!");
                if (value < 200 || value > 250000)
                    throw new ArgumentException("Günlük kira ücreti 200 TL ile 250.000 TL arasında gerçekçi bir değer olmalıdır!");

                _dailyRate = decimal.Round(value, 2);
            }
        }

        /// <summary>
        /// Aracın güncel durumu (Müsait / Kirada).
        /// </summary>
        public VehicleStatus Status
        {
            get { return _status; }
            protected set { _status = value; }
        }

        /// <summary>
        /// IRentable arayüzü özelliği: Araç müsait mi?
        /// </summary>
        public bool IsAvailable
        {
            get { return _status == VehicleStatus.Musait; }
        }

        /// <summary>
        /// Tablo ve listelerde gösterilecek Türkçe durum metni.
        /// </summary>
        public string StatusText
        {
            get { return _status == VehicleStatus.Musait ? "Müsait" : "Kirada"; }
        }

        /// <summary>
        /// Alt sınıfların kendi araç kategorisini döndürdüğü soyut özellik.
        /// </summary>
        public abstract string VehicleType { get; }

        /// <summary>
        /// Alt sınıfların kendine özgü teknik detayını döndürdüğü soyut özellik.
        /// </summary>
        public abstract string SpecialDetail { get; }

        /// <summary>
        /// Kurucu metot (Constructor): Ortak araç bilgilerini doğrulayarak başlatır.
        /// </summary>
        protected Vehicle(int id, string plateNumber, string brand, string model, int year, decimal dailyRate)
        {
            Id = id;
            PlateNumber = plateNumber;
            Brand = brand;
            Model = model;
            Year = year;
            DailyRate = dailyRate;
            _status = VehicleStatus.Musait;
        }

        /// <summary>
        /// SOYUT METOT (Abstract Method) & ÇOK BİÇİMLİLİK (Polymorphism):
        /// Her araç türü kendi fiyatlandırma ve indirim/ek hizmet kurallarına göre bu metodu override eder.
        /// </summary>
        public abstract decimal CalculateRentalPrice(int days);

        /// <summary>
        /// Ücret hesaplamasının detay açıklamasını döndüren sanal (virtual) metot.
        /// </summary>
        public virtual string GetPricingBreakdown(int days)
        {
            decimal total = CalculateRentalPrice(days);
            return string.Format("{0} Gün x {1:N2} ₺ = {2:N2} ₺", days, DailyRate, total);
        }

        /// <summary>
        /// Aracı kirada olarak işaretler. Zaten kiradaysa hata fırlatır.
        /// </summary>
        public void MarkAsRented()
        {
            if (!IsAvailable)
                throw new InvalidOperationException("Bu araç zaten kirada olduğu için tekrar kiralanamaz!");

            _status = VehicleStatus.Kirada;
        }

        /// <summary>
        /// Aracı iade alır ve yeniden Müsait durumuna getirir.
        /// </summary>
        public void MarkAsReturned()
        {
            _status = VehicleStatus.Musait;
        }

        public override string ToString()
        {
            return string.Format("[{0}] {1} - {2} {3} ({4}) - {5:N2} ₺/Gün", VehicleType, PlateNumber, Brand, Model, Year, DailyRate);
        }
    }
}
