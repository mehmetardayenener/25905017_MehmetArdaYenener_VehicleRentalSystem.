using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// KAPSÜLLEME (Encapsulation):
    /// Müşteri bilgilerini ve sıkı girdi doğrulamalarını içeren sınıf.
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
        /// Müşteri Adı. Sadece harf ve boşluk içerebilir, rakam veya sembol kabul etmez.
        /// </summary>
        public string FirstName
        {
            get { return _firstName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Müşteri adı boş bırakılamaz!");

                string clean = Regex.Replace(value.Trim(), @"\s+", " ");
                if (clean.Length < 2 || clean.Length > 40)
                    throw new ArgumentException("Müşteri adı 2 ile 40 karakter arasında olmalıdır!");

                if (!Regex.IsMatch(clean, @"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$"))
                    throw new ArgumentException("Geçersiz müşteri adı! Ad alanında rakam veya özel sembol kullanılamaz.");

                // Aynı harfin anlamsızca tekrar edilmesini engelle (Örn: "aaaa" veya "xxxx")
                if (clean.Distinct().Count() < 2)
                    throw new ArgumentException("Lütfen geçerli ve anlamlı bir müşteri adı giriniz!");

                _firstName = clean;
            }
        }

        /// <summary>
        /// Müşteri Soyadı. Sadece harf içerebilir, rakam veya sembol kabul etmez.
        /// </summary>
        public string LastName
        {
            get { return _lastName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Müşteri soyadı boş bırakılamaz!");

                string clean = Regex.Replace(value.Trim(), @"\s+", " ");
                if (clean.Length < 2 || clean.Length > 40)
                    throw new ArgumentException("Müşteri soyadı 2 ile 40 karakter arasında olmalıdır!");

                if (!Regex.IsMatch(clean, @"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$"))
                    throw new ArgumentException("Geçersiz müşteri soyadı! Soyad alanında rakam veya özel sembol kullanılamaz.");

                if (clean.Distinct().Count() < 2)
                    throw new ArgumentException("Lütfen geçerli ve anlamlı bir müşteri soyadı giriniz!");

                _lastName = clean.ToUpperInvariant();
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

                // Boşluk, tire ve parantezleri temizle
                string digitsOnly = Regex.Replace(value, @"[\s\-\(\)]", "");

                if (!Regex.IsMatch(digitsOnly, @"^0?5\d{9}$"))
                {
                    throw new ArgumentException("Geçersiz telefon numarası! Telefon numarası 05XX XXX XX XX formatında (10 veya 11 rakam) olmalıdır.");
                }

                if (digitsOnly.Length == 10)
                    digitsOnly = "0" + digitsOnly;

                // Okunabilir biçimde formatla: 05XX XXX XX XX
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
