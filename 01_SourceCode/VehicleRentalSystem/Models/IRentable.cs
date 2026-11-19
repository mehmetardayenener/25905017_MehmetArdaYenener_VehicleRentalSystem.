using System;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// SOYUTLAMA (Abstraction - Interface):
    /// Kiralanabilir tüm araç nesneleri için ortak davranış sözleşmesini tanımlar.
    /// </summary>
    public interface IRentable
    {
        /// <summary>
        /// Aracın şu anda kiralanmaya uygun (Müsait) olup olmadığını döndürür.
        /// </summary>
        bool IsAvailable { get; }

        /// <summary>
        /// Belirtilen gün sayısına göre aracın toplam kiralama ücretini hesaplar.
        /// </summary>
        decimal CalculateRentalPrice(int days);

        /// <summary>
        /// Aracı kirada durumuna geçirir.
        /// </summary>
        void MarkAsRented();

        /// <summary>
        /// Aracı iade alır ve yeniden müsait duruma geçirir.
        /// </summary>
        void MarkAsReturned();
    }
}
