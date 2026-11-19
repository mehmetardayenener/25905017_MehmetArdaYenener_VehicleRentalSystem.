using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// KAPSÜLLEME (Encapsulation):
    /// Müşteri bilgilerini ve sıkı Türkçe fonetik / karakter doğrulamalarını içeren sınıf.
    /// Rastgele harf dizilerini ("asdfg", "qwert", "xxyyzz", "trklm" vb.) kesin olarak reddeder.
    /// </summary>
    public class Customer
    {
        private int _id;
        private string _firstName;
        private string _lastName;
        private string _phone;
        private string _licenseNumber;

        private static readonly string Vowels = "aeıioöuüAEIİOÖUÜ";

        public int Id
        {
            get { return _id; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Müşteri ID değeri 0'dan büyük olmalıdır!");
                _id = value;
            }
        }

        /// <summary>
        /// Girilen ad veya soyadın gerçek bir insan ismine uygun olup olmadığını (sesli/sessiz harf dengesi,
        /// ardışık sessiz/sesli sınırı ve klavye dizilimi kontrolü ile) denetler.
        /// </summary>
        private static void ValidateHumanName(string clean, string fieldLabel)
        {
            if (clean.Length < 2 || clean.Length > 35)
                throw new ArgumentException(string.Format("Müşteri {0} 2 ile 35 karakter arasında olmalıdır!", fieldLabel));

            if (!Regex.IsMatch(clean, @"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$"))
                throw new ArgumentException(string.Format("Geçersiz müşteri {0}! Bu alanda rakam veya özel sembol kullanılamaz.", fieldLabel));

            // Yaygın rastgele klavye tuşlamalarını ve anlamsız kelimeleri engelle
            if (Regex.IsMatch(clean, @"(?i)(asdf|qwer|zxcv|hjkl|bnm|tyui|ghjk|dfgh|cvbn|fghj|rtyu|vbnm|deneme|test|random|isim|soyisim|abc|xyz)"))
                throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Rastgele klavye tuşlamaları veya test kelimeleri kabul edilmez. Lütfen gerçek bir {0} giriniz (Örn: Ahmet, Zeynep, Yılmaz, Kaya).", fieldLabel, clean));

            string[] words = clean.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string word in words)
            {
                if (word.Length < 2)
                    throw new ArgumentException(string.Format("Müşteri {0} tek harften oluşamaz!", fieldLabel));

                // Aynı harfin arka arkaya 3 veya daha fazla tekrarını engelle ("aaa", "kkk").
                // İkili ünsüz tekrarına izin verilir (Örn: Abdullah, Muhammed, Hakkı, İzzet).
                if (Regex.IsMatch(word, @"(?i)([a-zğüşıöç])\1\1"))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Aynı harfin 3 veya daha fazla ardışık tekrarı kabul edilmez.", fieldLabel, word));

                // Türkçe alfabe dışı anlamsız harf karakterlerini denetle (q, w, x)
                if (Regex.IsMatch(word, @"(?i)[qwx]"))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Lütfen geçerli Türkçe karakterlerle gerçek bir {0} giriniz.", fieldLabel, word));

                int vowelCount = 0;
                int consecutiveVowels = 0;
                int consecutiveConsonants = 0;

                for (int i = 0; i < word.Length; i++)
                {
                    char ch = word[i];
                    if (Vowels.IndexOf(ch) >= 0)
                    {
                        vowelCount++;
                        consecutiveVowels++;
                        consecutiveConsonants = 0;
                        if (consecutiveVowels > 2)
                            throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Yan yana 2'den fazla sesli harf gelemez.", fieldLabel, word));
                    }
                    else if (char.IsLetter(ch))
                    {
                        consecutiveConsonants++;
                        consecutiveVowels = 0;
                        // Türkçede yan yana 3'ten fazla sessiz harf gelemez ve kelime başında 2 sessiz ("br", "kr", "st" hariç) rastgele giriş sayılır
                        if (consecutiveConsonants > 3 || (i == 1 && consecutiveConsonants == 2 && !Regex.IsMatch(word.Substring(0, 2), @"(?i)^(br|kr|pr|st|tr|sp|sk|pl|bl|fl|kl)$")))
                            throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Rastgele harf dizisi tespit edildi (hece yapısı geçersiz).", fieldLabel, word));
                    }
                }

                // Sesli harf oranı en az %20, en fazla %75 olmalıdır
                double vowelRatio = (double)vowelCount / word.Length;
                if (vowelCount == 0 || vowelRatio < 0.20 || vowelRatio > 0.75)
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Lütfen gerçek ve anlamlı bir {0} giriniz.", fieldLabel, word));
            }
        }

        /// <summary>
        /// Müşteri Adı. Sadece gerçekçi insan adlarını kabul eder, rastgele harf dizilerini reddeder.
        /// </summary>
        public string FirstName
        {
            get { return _firstName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Müşteri adı boş bırakılamaz!");

                string clean = Regex.Replace(value.Trim(), @"\s+", " ");
                ValidateHumanName(clean, "adı");

                CultureInfo trCulture = new CultureInfo("tr-TR");
                _firstName = trCulture.TextInfo.ToTitleCase(clean.ToLower(trCulture));
            }
        }

        /// <summary>
        /// Müşteri Soyadı. Sadece gerçekçi soyadlarını kabul eder, rastgele harf dizilerini reddeder.
        /// </summary>
        public string LastName
        {
            get { return _lastName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Müşteri soyadı boş bırakılamaz!");

                string clean = Regex.Replace(value.Trim(), @"\s+", " ");
                ValidateHumanName(clean, "soyadı");

                _lastName = clean.ToUpper(new CultureInfo("tr-TR"));
            }
        }

        /// <summary>
        /// Telefon Numarası. 05XX XXX XX XX veya 5XX XXX XX XX formatında 10-11 hane olmalıdır.
        /// </summary>
        public string Phone
        {
            get { return _phone; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Telefon numarası boş bırakılamaz!");

                string digitsOnly = Regex.Replace(value, @"[\s\-\(\)]", "");

                if (!Regex.IsMatch(digitsOnly, @"^0?5\d{9}$"))
                {
                    throw new ArgumentException("Geçersiz telefon numarası! Telefon numarası 05XX XXX XX XX formatında (10 veya 11 rakam) olmalıdır.");
                }

                if (digitsOnly.Length == 10)
                    digitsOnly = "0" + digitsOnly;

                _phone = string.Format("{0} {1} {2} {3}",
                    digitsOnly.Substring(0, 4),
                    digitsOnly.Substring(4, 3),
                    digitsOnly.Substring(7, 2),
                    digitsOnly.Substring(9, 2));
            }
        }

        /// <summary>
        /// Sürücü Belgesi (Ehliyet) Numarası. 5 ile 15 karakter arasında harf/rakam olmalı ve en az 2 rakam içermelidir.
        /// </summary>
        public string LicenseNumber
        {
            get { return _licenseNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ehliyet numarası boş bırakılamaz!");

                string clean = value.Trim().ToUpperInvariant();
                if (clean.Length < 5 || clean.Length > 15)
                    throw new ArgumentException("Ehliyet numarası 5 ile 15 karakter arasında olmalıdır!");

                if (!Regex.IsMatch(clean, @"^[A-Z0-9\-]+$") || clean.Count(char.IsDigit) < 2)
                {
                    throw new ArgumentException("Geçersiz ehliyet numarası! Ehliyet numarası özel sembol içeremez ve en az 2 rakam barındırmalıdır (Örn: TR-349821).");
                }

                _licenseNumber = clean;
            }
        }

        public string FullName
        {
            get { return string.Format("{0} {1}", FirstName, LastName); }
        }

        public Customer(int id, string firstName, string lastName, string phone, string licenseNumber)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Phone = phone;
            LicenseNumber = licenseNumber;
        }

        public override string ToString()
        {
            return string.Format("{0} (Ehliyet: {1} - Tel: {2})", FullName, LicenseNumber, Phone);
        }
    }
}
