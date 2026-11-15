using System;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// KALITIM (Inheritance) & ÇOK BİÇİMLİLİK (Polymorphism):
    /// SUV / Arazi Aracı sınıfı. Vehicle soyut sınıfından türetilmiştir.
    /// </summary>
    public class Suv : Vehicle
    {
        private bool _isFourWheelDrive;

        /// <summary>
        /// 4x4 Çekiş sistemine sahip olup olmadığını belirtir.
        /// </summary>
        public bool IsFourWheelDrive
        {
            get { return _isFourWheelDrive; }
            set { _isFourWheelDrive = value; }
        }

        public override string VehicleType
        {
            get { return "SUV / Arazi"; }
        }

        public override string SpecialDetail
        {
            get { return IsFourWheelDrive ? "4x4 Arazi Çekişli (+%10 Arazi Güvencesi)" : "4x2 Şehir Tipi SUV"; }
        }

        public Suv(int id, string plateNumber, string brand, string model, int year, decimal dailyRate, bool isFourWheelDrive = true)
            : base(id, plateNumber, brand, model, year, dailyRate)
        {
            IsFourWheelDrive = isFourWheelDrive;
        }

        /// <summary>
        /// ÇOK BİÇİMLİLİK (Override):
        /// 4x4 SUV araçlarda arazi sigorta ve bakım payı olarak günlük ücrete %10 ek hizmet bedeli eklenir.
        /// </summary>
        public override decimal CalculateRentalPrice(int days)
        {
            if (days <= 0)
                throw new ArgumentException("Kiralama süresi en az 1 gün olmalıdır!");

            decimal baseTotal = DailyRate * days;
            if (IsFourWheelDrive)
            {
                return decimal.Round(baseTotal * 1.10m, 2);
            }
            return decimal.Round(baseTotal, 2);
        }

        public override string GetPricingBreakdown(int days)
        {
            decimal baseTotal = DailyRate * days;
            decimal finalTotal = CalculateRentalPrice(days);
            if (IsFourWheelDrive)
            {
                return string.Format("{0} Gün x {1:N2} ₺ = {2:N2} ₺ (+%10 4x4 Arazi Güvence Payı -> {3:N2} ₺)", days, DailyRate, baseTotal, finalTotal);
            }
            return string.Format("{0} Gün x {1:N2} ₺ = {2:N2} ₺ (Standart 4x2 SUV Tarifesi)", days, DailyRate, finalTotal);
        }
    }
}
