using System;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// KALITIM (Inheritance) & ÇOK BİÇİMLİLİK (Polymorphism):
    /// Otomobil (Binek Araç) sınıfı. Vehicle soyut sınıfından türetilmiştir.
    /// </summary>
    public class Car : Vehicle
    {
        private int _doorCount;
        private string _transmissionType;

        /// <summary>
        /// Kapı sayısı (2 ile 5 arasında olmalıdır).
        /// </summary>
        public int DoorCount
        {
            get { return _doorCount; }
            set
            {
                if (value < 2 || value > 5)
                    throw new ArgumentException("Otomobil kapı sayısı 2 ile 5 arasında olmalıdır!");
                _doorCount = value;
            }
        }

        /// <summary>
        /// Vites tipi (Otomatik / Manuel).
        /// </summary>
        public string TransmissionType
        {
            get { return _transmissionType; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Vites tipi boş bırakılamaz!");
                _transmissionType = value.Trim();
            }
        }

        public override string VehicleType
        {
            get { return "Otomobil"; }
        }

        public override string SpecialDetail
        {
            get { return string.Format("{0} Kapı, {1}", DoorCount, TransmissionType); }
        }

        public Car(int id, string plateNumber, string brand, string model, int year, decimal dailyRate, int doorCount = 4, string transmissionType = "Otomatik")
            : base(id, plateNumber, brand, model, year, dailyRate)
        {
            DoorCount = doorCount;
            TransmissionType = transmissionType;
        }

        /// <summary>
        /// ÇOK BİÇİMLİLİK (Override):
        /// Otomobillerde temel ücret (Günlük Ücret x Gün Sayısı) olarak hesaplanır.
        /// 7 gün ve üzeri uzun dönem kiralamalarda %10 sadakat indirimi uygulanır.
        /// </summary>
        public override decimal CalculateRentalPrice(int days)
        {
            if (days <= 0)
                throw new ArgumentException("Kiralama süresi en az 1 gün olmalıdır!");

            decimal baseTotal = DailyRate * days;
            if (days >= 7)
            {
                return decimal.Round(baseTotal * 0.90m, 2); // 7+ gün %10 indirim
            }
            return decimal.Round(baseTotal, 2);
        }

        public override string GetPricingBreakdown(int days)
        {
            decimal baseTotal = DailyRate * days;
            decimal finalTotal = CalculateRentalPrice(days);
            if (days >= 7)
            {
                return string.Format("{0} Gün x {1:N2} ₺ = {2:N2} ₺ (7+ Gün %10 Otomobil İndirimi -> {3:N2} ₺)", days, DailyRate, baseTotal, finalTotal);
            }
            return string.Format("{0} Gün x {1:N2} ₺ = {2:N2} ₺ (Standart Otomobil Tarifesi)", days, DailyRate, finalTotal);
        }
    }
}
