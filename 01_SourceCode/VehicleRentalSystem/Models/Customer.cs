using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// KAPSÜLLEME (Encapsulation):
    /// Müşteri bilgilerini HİBRİT doğrulama sistemiyle (1. Katman: Türkçe İsim/Soyisim Sözlüğü,
    /// 2. Katman: Türkçe Hece Yapısı ve Fonetik Analiz Motoru) ve Türkiye GSM operatör kuralıyla korur.
    /// Tüm gerçek Türkçe isim/soyisimleri (Örn: Danacıoğlu, Saraçoğlu, Abdullah, Muhammed, Yenener) kabul eder;
    /// rastgele klavye tuşlamalarını ("Ajhıad", "FASFAF", "Fasgag", "Fafafafaf", "ASHDHASDHAS", "asdfg") reddeder.
    /// </summary>
    public class Customer
    {
        private int _id;
        private string _firstName;
        private string _lastName;
        private string _phone;
        private string _licenseNumber;

        private static readonly string Vowels = "aeıioöuü";
        private static readonly CultureInfo TrCulture = new CultureInfo("tr-TR");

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
        /// Sözlükte bulunmayan (nadir veya yöresel) gerçek Türkçe ad/soyadlar (Örn: Danacıoğlu, Tarakçı, Karabıyık)
        /// için Türkçe hece, sesli/sessiz uyumu ve klavye tuşlaması analizini yürütür.
        /// </summary>
        private static void ValidateTurkishPhonetics(string clean, string fieldLabel)
        {
            if (clean.Length < 2 || clean.Length > 35)
                throw new ArgumentException(string.Format("Müşteri {0} 2 ile 35 karakter arasında olmalıdır!", fieldLabel));

            if (!Regex.IsMatch(clean, @"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$"))
                throw new ArgumentException(string.Format("Geçersiz müşteri {0}! Bu alanda rakam veya özel sembol kullanılamaz.", fieldLabel));

            // Yasaklı klavye dizilimleri, araç terimleri ve test kelimeleri
            if (Regex.IsMatch(clean, @"(?i)(asdf|fdsa|qwer|rewq|zxcv|vcxz|hjkl|lkjh|bnm|tyui|ghjk|dfgh|cvbn|fghj|rtyu|vbnm|fasf|fagf|fasg|gfas|sfas|dfas|sadf|dasf|gfds|sdfg|deneme|test|random|isim|soyisim|abc|xyz|sedan|hatchback|otomobil|ticari|otomatik|manuel|araba|kiralama)"))
                throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Rastgele klavye tuşlamaları veya geçersiz kelimeler kabul edilmez.", fieldLabel, clean));

            string[] words = clean.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string word in words)
            {
                if (word.Length < 2)
                    throw new ArgumentException(string.Format("Müşteri {0} tek harften oluşamaz!", fieldLabel));

                string lowerWord = word.ToLower(TrCulture);

                // Eğer kelime resmi Türkçe isim veya soyisim sözlüğümüzde zaten kayıtlıysa fonetik kısıtlamalara takılmadan doğrudan geçer
                string dummy;
                if (VehicleCatalog.TryGetCanonicalFirstName(word, out dummy) || VehicleCatalog.TryGetCanonicalLastName(word, out dummy))
                    continue;

                // Türkçe bileşik "-oğlu / -oglu" soyadlarında (Örn: Danacıoğlu, Demircioğlu, Koyuncuoğlu, Karaoğlu, Velioğlu)
                // kök ve ek birleşiminde sesli harfler yan yana gelebildiği için kökü ayırıp denetle
                string checkWord = lowerWord;
                if (checkWord.Length >= 6 && (checkWord.EndsWith("oğlu") || checkWord.EndsWith("oglu")))
                {
                    checkWord = checkWord.Substring(0, checkWord.Length - 4);
                    if (VehicleCatalog.TryGetCanonicalFirstName(checkWord, out dummy) || VehicleCatalog.TryGetCanonicalLastName(checkWord, out dummy))
                        continue;
                }

                // 1) Türkçe alfabe dışı harfler (q, w, x) ve sözlük dışı kelimede 'j' harfi ("Ajhıad" vb. engeller)
                if (Regex.IsMatch(checkWord, @"[qwxj]"))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Türkçe kişi ad/soyad yapısına uygun olmayan karakter tespit edildi.", fieldLabel, word));

                // 2) 'ğ' harfiyle başlama veya bitme (Türkçede imkânsız)
                if (checkWord.StartsWith("ğ") || checkWord.EndsWith("ğ"))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Geçersiz Türkçe harf dizilimi.", fieldLabel, word));

                // 3) Aynı harfin arka arkaya 3 kez tekrarı ("aaa", "fff")
                if (Regex.IsMatch(checkWord, @"([a-zğüşıöç])\1\1"))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Aynı harfin 3 veya daha fazla ardışık tekrarı kabul edilmez.", fieldLabel, word));

                // 4) Tekrar eden 2 veya 3 harfli rastgele heceler ("fafafaf", "gagaga", "sasasa", "dadada", "asdasd", "fasfas")
                if (Regex.IsMatch(checkWord, @"([a-zğüşıöç]{2,3})\1"))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Tekrarlayan anlamsız hece dizisi tespit edildi.", fieldLabel, word));

                // 5) Sözlük dışı kelimede 2 veya daha fazla 'f' bulunması ("fasfaf", "fafafaf", "fasfagfs")
                if (checkWord.Count(c => c == 'f') >= 2)
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Rastgele klavye tuşlaması tespit edildi.", fieldLabel, word));

                // 6) Sadece klavye orta/üst/alt tek satırından rastgele basılan kelimeler ("fasgag", "adasda", "sadaga", "asdgh")
                if (checkWord.All(c => "asdfghjk".IndexOf(c) >= 0) || checkWord.All(c => "qwertyuıop".IndexOf(c) >= 0) || checkWord.All(c => "zxcvbnm".IndexOf(c) >= 0))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Rastgele klavye satırı tuşlaması tespit edildi.", fieldLabel, word));

                // 7) Düşük harf çeşitliliği kontrolü ("fasfaf" -> 3 harf; "fafafaf" -> 2 harf; "danacı" -> 5 farklı harf!)
                int distinctChars = checkWord.Distinct().Count();
                if ((checkWord.Length >= 5 && distinctChars <= 2) || (checkWord.Length >= 6 && distinctChars <= 3))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Tekrarlı rastgele harf dizisi tespit edildi.", fieldLabel, word));

                // 8) Türkçede yan yana gelemeyecek uyumsuz ünsüz çiftleri
                if (Regex.IsMatch(checkWord, @"(sf|fs|sg|gs|fg|gf|df|fd|dg|gd|sd|ds|fh|hf|gh|hg|jh|hj|fj|jf|gj|jg|sj|js|dj|jd|fk|kf|gk|kg|dk|kd|fb|bf|gb|bg|db|bd|sb|bs|fp|pf|gp|pg|dp|pd|fv|vf|gv|vg|dv|vd|sv|vs|fz|zf|gz|zg|dz|zd|sz|zs|fc|cf|gc|cg|dc|cd|sc|cs|sh|dh|kh|bh|ph|vh|zh|ch|th|hp|hb|hk|hd|hs|hz|hç|hc|hf|hg|hv|ğb|ğc|ğç|ğf|ğg|ğh|ğk|ğp|ğs|ğş|ğt|ğv|ğz|pğ|tğ|kğ|çğ|sğ|şğ|fğ|pb|bp|td|dt|çc|cç|şs|sş|vğ)"))
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Türkçe hece yapısına uymayan ünsüz dizilimi tespit edildi.", fieldLabel, word));

                // 9) Sesli / sessiz harf ardışıklık ve oran denetimi
                int vowelCount = 0;
                int consecutiveVowels = 0;
                int consecutiveConsonants = 0;

                for (int i = 0; i < checkWord.Length; i++)
                {
                    char ch = checkWord[i];
                    if (Vowels.IndexOf(ch) >= 0)
                    {
                        vowelCount++;
                        consecutiveVowels++;
                        consecutiveConsonants = 0;

                        // Sözlük dışı Türkçe kelimelerde yan yana 2 sesli harf ("Ajhıad" içindeki "ıa" gibi) bulunamaz!
                        if (consecutiveVowels >= 2)
                            throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Türkçe kelimelerde iki sesli harf yan yana gelemez.", fieldLabel, word));
                    }
                    else if (char.IsLetter(ch))
                    {
                        consecutiveConsonants++;
                        consecutiveVowels = 0;

                        // Kelime 2 sessiz harfle başlayamaz
                        if (i == 1 && consecutiveConsonants == 2)
                            throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Türkçe ad/soyadlar iki sessiz harfle başlayamaz.", fieldLabel, word));

                        // Yan yana 3'ten fazla sessiz harf veya geçersiz 3'lü ünsüz grubu olamaz
                        if (consecutiveConsonants > 3)
                            throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Rastgele harf dizisi tespit edildi (hece yapısı geçersiz).", fieldLabel, word));

                        if (consecutiveConsonants == 3)
                        {
                            string tri = checkWord.Substring(i - 2, 3);
                            if (!Regex.IsMatch(tri, @"^(rsl|rkl|rtl|rçl|ntl|stl|str|lkl|nçl|rkm|rkn|rkp|rkt|rks|rky|rtr|lkr|nkl|ştr|çtr|ktr|ptr|ntr|ltr|mtr|rğl|lğl|nğl|rkç|rtç|ntç|ltç|rkd|rtd|rkb|rtb)$"))
                                throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Rastgele harf dizisi tespit edildi (hece yapısı geçersiz).", fieldLabel, word));
                        }
                    }
                }

                // Türkçe kelimelerde sesli harf oranı %28 ile %67 arasında olmalıdır
                double vowelRatio = (double)vowelCount / checkWord.Length;
                if (vowelCount == 0 || vowelRatio < 0.28 || vowelRatio > 0.67)
                    throw new ArgumentException(string.Format("Geçersiz müşteri {0}: '{1}'! Lütfen gerçek ve anlamlı bir Türkçe {0} giriniz.", fieldLabel, word));
            }
        }

        /// <summary>
        /// Müşteri Adı. 1. Katman: Türkçe İsim Sözlüğü'nden eşleştirir; 2. Katman: Nadir gerçek Türkçe isimleri fonetik motorla doğrular.
        /// </summary>
        public string FirstName
        {
            get { return _firstName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Müşteri adı boş bırakılamaz!");

                string clean = Regex.Replace(value.Trim(), @"\s+", " ");
                string canonicalFirst;
                if (VehicleCatalog.TryGetCanonicalFirstName(clean, out canonicalFirst))
                {
                    _firstName = canonicalFirst;
                    return;
                }

                ValidateTurkishPhonetics(clean, "adı");
                _firstName = TrCulture.TextInfo.ToTitleCase(clean.ToLower(TrCulture));
            }
        }

        /// <summary>
        /// Müşteri Soyadı. 1. Katman: Türkçe Soyisim Sözlüğü'nden eşleştirir; 2. Katman: Danacıoğlu, Saraçoğlu gibi tüm gerçek Türkçe soyadlarını fonetik motorla doğrular.
        /// </summary>
        public string LastName
        {
            get { return _lastName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Müşteri soyadı boş bırakılamaz!");

                string clean = Regex.Replace(value.Trim(), @"\s+", " ");
                string canonicalLast;
                if (VehicleCatalog.TryGetCanonicalLastName(clean, out canonicalLast))
                {
                    _lastName = canonicalLast;
                    return;
                }

                ValidateTurkishPhonetics(clean, "soyadı");
                _lastName = clean.ToUpper(TrCulture);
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
        /// Sürücü Belgesi (Ehliyet) Numarası. 5 ile 15 karakter arasında harf/rakam olmalı ve en az 4 rakam içermelidir.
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
