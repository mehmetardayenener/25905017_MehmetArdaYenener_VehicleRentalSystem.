using System;

namespace VehicleRentalSystem.Models
{
    /// <summary>
    /// Araç durumunu (Müsait / Kirada) belirten numaralandırma (Enum) yapısı.
    /// </summary>
    public enum VehicleStatus
    {
        Musait = 0,
        Kirada = 1
    }

    /// <summary>
    /// Kiralama kaydının durumunu (Aktif / Tamamlandı) belirten Enum yapısı.
    /// </summary>
    public enum RentalStatus
    {
        Aktif = 0,
        Tamamlandi = 1
    }
}
