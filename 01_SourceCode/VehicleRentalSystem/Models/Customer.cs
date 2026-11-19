using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// KAPSÜLLEME (Encapsulation):
    /// Müşteri bilgilerini ve Türkçe İsim/Soyisim Sözlüğü (VehicleCatalog) + GSM operatör doğrulamalarını içeren sınıf.
    /// Sözlükte bulunmayan rastgele harf dizilerini ("Ajhıad", "fasfaf", "fasgag", "asdfg" vb.) kesin olarak reddeder.
    /// </summary>
    public class Customer
    {
        private int _id;
        private string _firstName;
        private string _lastName;
        private string _phone;
        private string _licenseNumber;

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
        /// Müşteri Adı. Yalnızca Türkçe İsim Sözlüğü'nde (VehicleCatalog) kayıtlı gerçek Türkçe kişi adlarını kabul eder.
        /// </summary>
        public string FirstName
        {
            get { return _firstName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Müşteri adı boş bırakılamaz!");

                string clean = Regex.Replace(value.Trim(), @"\s+", " ");
                if (!Regex.IsMatch(clean, @"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$"))
                    throw new ArgumentException("Geçersiz müşteri adı! Müşteri adında rakam veya özel sembol kullanılamaz.");

                string canonicalFirst;
                if (!VehicleCatalog.TryGetCanonicalFirstName(clean, out canonicalFirst))
                {
                    throw new ArgumentException(string.Format(
                        "Geçersiz müşteri adı: '{0}'! Girilen ifade Türkçe İsim Sözlüğü'nde bulunamadı. Rastgele veya tanımsız isim girilemez; lütfen gerçek bir Türkçe isim giriniz (Örn: Ahmet, Mehmet, Arda, Zeynep, Elif).",
                        clean));
                }

                _firstName = canonicalFirst;
            }
        }

        /// <summary>
        /// Müşteri Soyadı. Yalnızca Türkçe Soyisim Sözlüğü'nde (VehicleCatalog) kayıtlı gerçek Türkçe soyadlarını kabul eder.
        /// </summary>
        public string LastName
        {
            get { return _lastName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Müşteri soyadı boş bırakılamaz!");

                string clean = Regex.Replace(value.Trim(), @"\s+", " ");
                if (!Regex.IsMatch(clean, @"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$"))
                    throw new ArgumentException("Geçersiz müşteri soyadı! Müşteri soyadında rakam veya özel sembol kullanılamaz.");

                string canonicalLast;
                if (!VehicleCatalog.TryGetCanonicalLastName(clean, out canonicalLast))
                {
                    throw new ArgumentException(string.Format(
                        "Geçersiz müşteri soyadı: '{0}'! Girilen ifade Türkçe Soyisim Sözlüğü'nde bulunamadı. Rastgele veya tanımsız soyadı girilemez; lütfen gerçek bir Türkçe soyadı giriniz (Örn: Yılmaz, Kaya, Demir, Çelik, Yenener).",
                        clean));
                }

                _lastName = canonicalLast;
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
