using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// KAPSÜLLEME (Encapsulation):
    /// Müşteri bilgilerini ve sıkı Türkçe fonetik / karakter / GSM operatör doğrulamalarını içeren sınıf.
    /// Rastgele harf dizilerini ("asdfg", "fasfaf", "fasgag", "fafafaf", "qwert" vb.) kesin olarak reddeder.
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
        /// Türkçe fonetik ünsüz uyumu, tekrarlı hece/harf sınırı ve klavye dizilimi kontrolü ile) denetler.
        /// </summary>
        private static void ValidateHumanName(string clean, string fieldLabel)
        {
            if (clean.Length < 2 || clean.Length > 35)
                throw new ArgumentException(string.Format("Müşteri {0} 2 ile 35 karakter arasında olmalıdır!", fieldLabel));

            if (!Regex.IsMatch(clean, @"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$"))
                throw new ArgumentException(string.Format("Geçersiz müşteri {0}! Bu alanda rakam veya özel sembol kullanılamaz.", fieldLabel));

            // Yaygın rastgele klavye tuşlamalarını, araç terimlerini ve anlamsız kelimeleri engelle
            if (Regex.IsMatch(clean, @"(?i)(asdf|fdsa|qwer|rewq|zxcv|vcxz|hjkl|bnm|tyui|ghjk|dfgh|cvbn|fghj|rtyu|vbnm|fasf|fagf|fasg|gfas|sfas|dfas|sadf|dasf|gfds|sdfg|deneme|test|random|isim|soyisim|abc|xyz|sedan|hatchback|otomobil|ticari|otomatik|manuel|araba|kiralama)"))
                throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Rastgele klavye tuşlamaları veya geçersiz kelimeler kabul edilmez. Lütfen gerçek bir {0} giriniz (Örn: Ahmet, Zeynep, Yılmaz, Kaya).", fieldLabel, clean));

            CultureInfo tr = new CultureInfo("tr-TR");
            string[] words = clean.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string word in words)
            {
                if (word.Length < 2)
                    throw new ArgumentException(string.Format("Müşteri {0} tek harften oluşamaz!", fieldLabel));

                string lowerWord = word.ToLower(tr);

                // 1) Aynı harfin arka arkaya 3 veya daha fazla tekrarını engelle ("aaa", "fff")
                if (Regex.IsMatch(lowerWord, @"([a-zğüşıöç])\1\1"))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Aynı harfin 3 veya daha fazla ardışık tekrarı kabul edilmez.", fieldLabel, word));

                // 2) Ardışık tekrar eden 2 veya 3 harfli rastgele heceleri engelle ("fafafa", "fasfas", "sasa", "dada", "gaga", "asdasd")
                // ("canan" içindeki "anan" hariç)
                if (!lowerWord.Equals("canan") && !lowerWord.Equals("handan") && Regex.IsMatch(lowerWord, @"([a-zğüşıöç]{2,3})\1"))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Tekrarlayan anlamsız hece dizisi tespit edildi.", fieldLabel, word));

                // 3) Türkçe alfabe dışı karakterleri denetle (q, w, x)
                if (Regex.IsMatch(lowerWord, @"[qwx]"))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Lütfen geçerli Türkçe karakterlerle gerçek bir {0} giriniz.", fieldLabel, word));

                // 4) Türkçe kişi adlarında ve soyadlarında yan yana ASLA gelemeyecek uyumsuz ünsüz çiftleri ("sf", "sg", "fg", "gf", "fs", "df", "fd", "sd", "ds", "dg", "gd" vb.)
                if (Regex.IsMatch(lowerWord, @"(sf|fs|sg|gs|fg|gf|df|fd|dg|gd|sd|ds|fh|hf|gh|hg|fj|jf|gj|jg|sj|js|dj|jd|fk|kf|gk|kg|dk|kd|fb|bf|gb|bg|db|bd|sb|bs|fp|pf|gp|pg|dp|pd|fv|vf|gv|vg|dv|vd|sv|vs|fz|zf|gz|zg|dz|zd|sz|zs|fc|cf|gc|cg|dc|cd|sc|cs)"))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Rastgele harf dizisi tespit edildi (Türkçe isim yapısına uygun değil).", fieldLabel, word));

                // 5) Bir kelimede 2 veya daha fazla 'f' harfi bulunması ("fasfaf", "fafafaf", "fasfagfs" gibi sol el klavye tuşlamaları - "afife" hariç)
                int fCount = lowerWord.Count(c => c == 'f');
                if (fCount >= 2 && !lowerWord.Equals("afife"))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Rastgele klavye tuşlaması tespit edildi.", fieldLabel, word));

                // 6) Klavyenin orta sırası (a, s, d, f, g, h, j, k) tuşlarına rastgele basılarak üretilen kelimeleri engelle ("fasgag", "adasda", "sadaga" vb.)
                bool onlyHomeRow = lowerWord.All(c => "asdfghjk".IndexOf(c) >= 0);
                if (onlyHomeRow && !lowerWord.Equals("safa") && !lowerWord.Equals("asaf") && !lowerWord.Equals("şafak"))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Klavye orta sıra (A-S-D-F-G) rastgele tuşlaması tespit edildi.", fieldLabel, word));

                // 7) 5 veya daha uzun bir kelimede sadece 2 veya 3 farklı harf kullanılması ("fasfaf" -> f,a,s; "fafafaf" -> f,a; "gagagag" -> g,a)
                int distinctCharCount = lowerWord.Distinct().Count();
                if ((lowerWord.Length >= 5 && distinctCharCount <= 2) || (lowerWord.Length >= 6 && distinctCharCount <= 3))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Tekrarlı rastgele harf dizisi tespit edildi.", fieldLabel, word));

                int vowelCount = 0;
                int consecutiveVowels = 0;
                int consecutiveConsonants = 0;

                for (int i = 0; i < lowerWord.Length; i++)
                {
                    char ch = lowerWord[i];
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
                        if (consecutiveConsonants > 2 && !Regex.IsMatch(lowerWord, @"(türk|kurt|mert|berk|alp|alt|üst|arslan|aslan|korkmaz|bozkurt|yıldırım|öztürk|aktürk)"))
                            throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Rastgele harf dizisi tespit edildi (hece yapısı geçersiz).", fieldLabel, word));

                        if (i == 1 && consecutiveConsonants == 2)
                            throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Türkçe isimler iki sessiz harfle başlayamaz.", fieldLabel, word));
                    }
                }

                // Sesli harf oranı en az %25, en fazla %70 olmalıdır
                double vowelRatio = (double)vowelCount / lowerWord.Length;
                if (vowelCount == 0 || vowelRatio < 0.25 || vowelRatio > 0.70)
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
        /// Telefon Numarası. Gerçek Türkiye GSM operatör kodlarıyla (053X, 054X, 0501/0505/0506/0507, 0551-0555/0559, 0561) uyumlu olmalıdır.
        /// </summary>
        public string Phone
        {
            get { return _phone; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Telefon numarası boş bırakılamaz!");

                string digitsOnly = Regex.Replace(value, @"[\s\-\(\)]", "");

                if (digitsOnly.Length == 10 && digitsOnly.StartsWith("5"))
                    digitsOnly = "0" + digitsOnly;

                if (!Regex.IsMatch(digitsOnly, @"^05(0[1567]|3[0-9]|4[0-9]|5[1-59]|61)\d{7}$"))
                {
                    throw new ArgumentException("Geçersiz telefon numarası! Lütfen geçerli bir Türkiye cep telefonu operatör koduyla (Örn: 0532, 0544, 0505, 0553) 11 haneli numara giriniz.");
                }

                // Son 7 hanenin tamamının aynı rakam olmasını ("0532 111 11 11") engelle
                string subscriberPart = digitsOnly.Substring(4);
                if (subscriberPart.Distinct().Count() <= 2)
                {
                    throw new ArgumentException("Geçersiz telefon numarası! Rastgele tekrarlayan rakamlardan oluşan telefon numarası girilemez.");
                }

                _phone = string.Format("{0} {1} {2} {3}",
                    digitsOnly.Substring(0, 4),
                    digitsOnly.Substring(4, 3),
                    digitsOnly.Substring(7, 2),
                    digitsOnly.Substring(9, 2));
            }
        }

        /// <summary>
        /// Sürücü Belgesi (Ehliyet) Numarası. 5 ile 15 karakter arasında harf/rakam olmalı ve en az 2 farklı rakam içermelidir.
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

                if (!Regex.IsMatch(clean, @"^[A-Z0-9\-]+$") || clean.Count(char.IsDigit) < 4)
                {
                    throw new ArgumentException("Geçersiz ehliyet numarası! Ehliyet numarası özel sembol içeremez ve en az 4 rakam barındırmalıdır (Örn: TR-341092).");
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
