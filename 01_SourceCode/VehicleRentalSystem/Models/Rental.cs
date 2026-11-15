using System;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// Bir müşterinin belirli bir aracı hangi tarihler arasında kiraladığını,
    /// toplam gün ve polimorfik olarak hesaplanan toplam ücreti tutan sınıf.
    /// </summary>
    public class Rental
    {
        private int _id;
        private Customer _customer;
        private Vehicle _vehicle;
        private DateTime _startDate;
        private DateTime _endDate;
        private int _totalDays;
        private decimal _totalPrice;
        private RentalStatus _status;
        private DateTime? _actualReturnDate;

        public int Id
        {
            get { return _id; }
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Kiralama ID 0'dan büyük olmalıdır!");
                _id = value;
            }
        }

        public Customer Customer
        {
            get { return _customer; }
            private set
            {
                if (value == null)
                    throw new ArgumentException("Kiralama için geçerli bir müşteri seçilmelidir!");
                _customer = value;
            }
        }

        public Vehicle Vehicle
        {
            get { return _vehicle; }
            private set
            {
                if (value == null)
                    throw new ArgumentException("Kiralama için geçerli bir araç seçilmelidir!");
                _vehicle = value;
            }
        }

        public DateTime StartDate
        {
            get { return _startDate; }
            private set { _startDate = value.Date; }
        }

        public DateTime EndDate
        {
            get { return _endDate; }
            private set { _endDate = value.Date; }
        }

        public int TotalDays
        {
            get { return _totalDays; }
            private set { _totalDays = value; }
        }

        public decimal TotalPrice
        {
            get { return _totalPrice; }
            private set { _totalPrice = value; }
        }

        public RentalStatus Status
        {
            get { return _status; }
            private set { _status = value; }
        }

        public DateTime? ActualReturnDate
        {
            get { return _actualReturnDate; }
            private set { _actualReturnDate = value; }
        }

        public string StatusText
        {
            get { return _status == RentalStatus.Aktif ? "Aktif (Kirada)" : "Tamamlandı (İade Edildi)"; }
        }

        public Rental(int id, Customer customer, Vehicle vehicle, DateTime startDate, DateTime endDate)
        {
            Id = id;
            Customer = customer;
            Vehicle = vehicle;

            DateTime cleanStart = startDate.Date;
            DateTime cleanEnd = endDate.Date;

            if (cleanStart < DateTime.Today.AddDays(-1))
                throw new ArgumentException("Kiralama başlangıç tarihi geçmiş bir tarih olamaz!");

            if (cleanEnd < cleanStart)
                throw new ArgumentException("Bitiş tarihi, başlangıç tarihinden önce olamaz!");

            int days = (cleanEnd - cleanStart).Days;
            if (days == 0)
                days = 1; // Aynı gün teslim kiralama en az 1 gün sayılır

            if (days > 365)
                throw new ArgumentException("Tek seferde en fazla 365 günlük kiralama yapılabilir!");

            StartDate = cleanStart;
            EndDate = cleanEnd;
            TotalDays = days;

            // ÇOK BİÇİMLİLİK (Polymorphism): Aracın kendi alt sınıfındaki CalculateRentalPrice metodu çağrılır
            TotalPrice = vehicle.CalculateRentalPrice(days);
            Status = RentalStatus.Aktif;
        }

        /// <summary>
        /// Kiralama işlemini tamamlar (İade alır) ve aracı yeniden Müsait durumuna geçirir.
        /// </summary>
        public void CompleteReturn()
        {
            if (Status == RentalStatus.Tamamlandi)
                throw new InvalidOperationException("Bu kiralama kaydı zaten daha önce iade edilmiş!");

            Status = RentalStatus.Tamamlandi;
            ActualReturnDate = DateTime.Now;
            Vehicle.MarkAsReturned();
        }
    }
}
