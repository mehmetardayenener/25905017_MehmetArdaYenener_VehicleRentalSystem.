using System;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// KALITIM (Inheritance) & ÇOK BİÇİMLİLİK (Polymorphism):
    /// Ticari / Panelvan araç sınıfı. Vehicle soyut sınıfından türetilmiştir.
    /// </summary>
    public class CommercialVehicle : Vehicle
    {
        private int _loadCapacityKg;

        /// <summary>
        /// Yük taşıma kapasitesi (Kg). 250 kg ile 10.000 kg arasında olmalıdır.
        /// </summary>
        public int LoadCapacityKg
        {
            get { return _loadCapacityKg; }
            set
            {
                if (value < 250 || value > 10000)
                    throw new ArgumentException("Ticari araç yük kapasitesi 250 kg ile 10.000 kg arasında olmalıdır!");
                _loadCapacityKg = value;
            }
        }

        public override string VehicleType
        {
            get { return "Ticari Araç"; }
        }

        public override string SpecialDetail
        {
            get { return string.Format("{0} kg Yük Kapasitesi (+%15 Ticari Kasko)", LoadCapacityKg); }
        }

        public CommercialVehicle(int id, string plateNumber, string brand, string model, int year, decimal dailyRate, int loadCapacityKg = 1500)
            : base(id, plateNumber, brand, model, year, dailyRate)
        {
            LoadCapacityKg = loadCapacityKg;
        }

        /// <summary>
        /// ÇOK BİÇİMLİLİK (Override):
        /// Ticari araçlarda ağır yük yıpranma ve ticari kasko payı olarak %15 ek bedel uygulanır.
        /// </summary>
        public override decimal CalculateRentalPrice(int days)
        {
            if (days <= 0)
                throw new ArgumentException("Kiralama süresi en az 1 gün olmalıdır!");

            decimal baseTotal = DailyRate * days;
            return decimal.Round(baseTotal * 1.15m, 2);
        }

        public override string GetPricingBreakdown(int days)
        {
            decimal baseTotal = DailyRate * days;
            decimal finalTotal = CalculateRentalPrice(days);
            return string.Format("{0} Gün x {1:N2} ₺ = {2:N2} ₺ (+%15 Ticari Yük/Kasko Payı -> {3:N2} ₺)", days, DailyRate, baseTotal, finalTotal);
        }
    }
}
