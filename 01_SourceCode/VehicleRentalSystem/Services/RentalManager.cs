using System;
using System.Collections.Generic;
using System.Linq;
using VehicleRentalSystem.Models;

namespace VehicleRentalSystem.Services
{
    /// <summary>
    /// KOLEKSİYONLAR / GENERICS (List&lt;T&gt;) ve OLAYLAR (Events/Delegates):
    /// Araç, müşteri ve kiralama koleksiyonlarını bellekte yöneten, doğrulama ve iş kurallarını yürüten servis sınıfı.
    /// </summary>
    public class RentalManager
    {
        private readonly List<Vehicle> _vehicles;
        private readonly List<Customer> _customers;
        private readonly List<Rental> _rentals;

        private int _nextVehicleId = 1;
        private int _nextCustomerId = 1;
        private int _nextRentalId = 1;

        /// <summary>
        /// Verilerde bir değişiklik olduğunda (ekleme, silme, güncelleme, kiralama, iade)
        /// tüm ekranları ve Dashboard sayaçlarını otomatik yenilemek için kullanılan olay (Event).
        /// </summary>
        public event EventHandler DataChanged;

        public RentalManager()
        {
            _vehicles = new List<Vehicle>();
            _customers = new List<Customer>();
            _rentals = new List<Rental>();

            SeedInitialData();
        }

        protected virtual void OnDataChanged()
        {
            var handler = DataChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        // ==================== DASHBOARD ÖZET METOTLARI ====================

        public int GetTotalVehicleCount()
        {
            return _vehicles.Count;
        }

        public int GetAvailableVehicleCount()
        {
            return _vehicles.Count(v => v.IsAvailable);
        }

        public int GetRentedVehicleCount()
        {
            return _vehicles.Count(v => !v.IsAvailable);
        }

        public int GetTotalCustomerCount()
        {
            return _customers.Count;
        }

        public int GetActiveRentalCount()
        {
            return _rentals.Count(r => r.Status == RentalStatus.Aktif);
        }

        public decimal GetTotalRevenue()
        {
            return _rentals.Sum(r => r.TotalPrice);
        }

        // ==================== ARAÇ YÖNETİMİ İŞLEMLERİ ====================

        public List<Vehicle> GetAllVehicles()
        {
            return _vehicles.OrderBy(v => v.Id).ToList();
        }

        public List<Vehicle> GetAvailableVehicles()
        {
            return _vehicles.Where(v => v.IsAvailable).OrderBy(v => v.Id).ToList();
        }

        public Vehicle GetVehicleById(int id)
        {
            return _vehicles.FirstOrDefault(v => v.Id == id);
        }

        public Vehicle AddVehicle(string vehicleCategory, string plateNumber, string brand, string model, int year, decimal dailyRate, int extraNumericParam = 4, string extraTextParam = "Otomatik", bool is4x4 = true)
        {
            if (string.IsNullOrWhiteSpace(vehicleCategory))
                throw new ArgumentException("Lütfen bir araç türü (Otomobil, SUV veya Ticari) seçiniz!");

            // Plaka tekrarı kontrolü (Önce geçici nesne oluşturularak plaka normalize edilir)
            Vehicle newVehicle;
            int assignedId = _nextVehicleId;

            switch (vehicleCategory)
            {
                case "Otomobil":
                    newVehicle = new Car(assignedId, plateNumber, brand, model, year, dailyRate, extraNumericParam, extraTextParam);
                    break;
                case "SUV / Arazi":
                    newVehicle = new Suv(assignedId, plateNumber, brand, model, year, dailyRate, is4x4);
                    break;
                case "Ticari Araç":
                    newVehicle = new CommercialVehicle(assignedId, plateNumber, brand, model, year, dailyRate, extraNumericParam);
                    break;
                default:
                    throw new ArgumentException("Geçersiz araç kategorisi seçildi!");
            }

            // Plaka tekrarı var mı?
            bool plateExists = _vehicles.Any(v => v.PlateNumber.Equals(newVehicle.PlateNumber, StringComparison.OrdinalIgnoreCase));
            if (plateExists)
            {
                throw new InvalidOperationException(string.Format("'{0}' plakalı bir araç sistemde zaten kayıtlıdır! Plaka tekrarına izin verilmez.", newVehicle.PlateNumber));
            }

            _vehicles.Add(newVehicle);
            _nextVehicleId++;
            OnDataChanged();
            return newVehicle;
        }

        public void UpdateVehicle(int id, string plateNumber, string brand, string model, int year, decimal dailyRate, int extraNumericParam = 4, string extraTextParam = "Otomatik", bool is4x4 = true)
        {
            Vehicle existing = GetVehicleById(id);
            if (existing == null)
                throw new InvalidOperationException("Güncellenecek araç bulunamadı!");

            // Normalize edilmiş plakayı kontrol etmek için geçici test
            Car tempCheck = new Car(1, plateNumber, brand, model, year, dailyRate);

            bool duplicatePlate = _vehicles.Any(v => v.Id != id && v.PlateNumber.Equals(tempCheck.PlateNumber, StringComparison.OrdinalIgnoreCase));
            if (duplicatePlate)
                throw new InvalidOperationException(string.Format("'{0}' plakası başka bir araca aittir! Aynı plaka kullanılamaz.", tempCheck.PlateNumber));

            existing.PlateNumber = plateNumber;
            existing.Brand = brand;
            existing.Model = model;
            existing.Year = year;
            existing.DailyRate = dailyRate;

            if (existing is Car)
            {
                Car c = (Car)existing;
                c.DoorCount = extraNumericParam;
                c.TransmissionType = extraTextParam;
            }
            else if (existing is Suv)
            {
                Suv s = (Suv)existing;
                s.IsFourWheelDrive = is4x4;
            }
            else if (existing is CommercialVehicle)
            {
                CommercialVehicle cv = (CommercialVehicle)existing;
                cv.LoadCapacityKg = extraNumericParam;
            }

            OnDataChanged();
        }

        public void DeleteVehicle(int id)
        {
            Vehicle existing = GetVehicleById(id);
            if (existing == null)
                throw new InvalidOperationException("Silinecek araç sistemde bulunamadı!");

            if (!existing.IsAvailable)
                throw new InvalidOperationException(string.Format("'{0}' plakalı araç şu anda KİRADA olduğu için silinemez! Önce aracın iade edilmesi gerekmektedir.", existing.PlateNumber));

            bool hasRentalHistory = _rentals.Any(r => r.Vehicle.Id == id);
            if (hasRentalHistory)
                throw new InvalidOperationException(string.Format("'{0}' plakalı aracın sistemde kiralama kaydı bulunduğu için silinmesi güvenlik gereği engellenmiştir!", existing.PlateNumber));

            _vehicles.Remove(existing);
            OnDataChanged();
        }

        // ==================== MÜŞTERİ YÖNETİMİ İŞLEMLERİ ====================

        public List<Customer> GetAllCustomers()
        {
            return _customers.OrderBy(c => c.Id).ToList();
        }

        public Customer GetCustomerById(int id)
        {
            return _customers.FirstOrDefault(c => c.Id == id);
        }

        public Customer AddCustomer(string firstName, string lastName, string phone, string licenseNumber)
        {
            Customer newCustomer = new Customer(_nextCustomerId, firstName, lastName, phone, licenseNumber);

            if (_customers.Any(c => c.LicenseNumber.Equals(newCustomer.LicenseNumber, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException(string.Format("'{0}' ehliyet numarasına sahip bir müşteri zaten kayıtlıdır!", newCustomer.LicenseNumber));

            if (_customers.Any(c => c.Phone.Equals(newCustomer.Phone, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException(string.Format("'{0}' telefon numarasına sahip bir müşteri zaten kayıtlıdır!", newCustomer.Phone));

            _customers.Add(newCustomer);
            _nextCustomerId++;
            OnDataChanged();
            return newCustomer;
        }

        public void UpdateCustomer(int id, string firstName, string lastName, string phone, string licenseNumber)
        {
            Customer existing = GetCustomerById(id);
            if (existing == null)
                throw new InvalidOperationException("Güncellenecek müşteri bulunamadı!");

            Customer tempCheck = new Customer(1, firstName, lastName, phone, licenseNumber);

            if (_customers.Any(c => c.Id != id && c.LicenseNumber.Equals(tempCheck.LicenseNumber, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException(string.Format("'{0}' ehliyet numarası başka bir müşteriye aittir!", tempCheck.LicenseNumber));

            if (_customers.Any(c => c.Id != id && c.Phone.Equals(tempCheck.Phone, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException(string.Format("'{0}' telefon numarası başka bir müşteriye aittir!", tempCheck.Phone));

            existing.FirstName = firstName;
            existing.LastName = lastName;
            existing.Phone = phone;
            existing.LicenseNumber = licenseNumber;

            OnDataChanged();
        }

        public void DeleteCustomer(int id)
        {
            Customer existing = GetCustomerById(id);
            if (existing == null)
                throw new InvalidOperationException("Silinecek müşteri bulunamadı!");

            bool hasActiveRental = _rentals.Any(r => r.Customer.Id == id && r.Status == RentalStatus.Aktif);
            if (hasActiveRental)
                throw new InvalidOperationException(string.Format("'{0}' isimli müşterinin üzerinde AKTİF KİRALAMA bulunduğu için bu müşteri silinemez!", existing.FullName));

            bool hasAnyRental = _rentals.Any(r => r.Customer.Id == id);
            if (hasAnyRental)
                throw new InvalidOperationException(string.Format("'{0}' isimli müşterinin geçmiş kiralama kaydı bulunduğu için silinmesi engellenmiştir!", existing.FullName));

            _customers.Remove(existing);
            OnDataChanged();
        }

        // ==================== KİRALAMA VE İADE İŞLEMLERİ ====================

        public List<Rental> GetAllRentals()
        {
            return _rentals.OrderByDescending(r => r.Id).ToList();
        }

        public List<Rental> GetActiveRentals()
        {
            return _rentals.Where(r => r.Status == RentalStatus.Aktif).OrderBy(r => r.Id).ToList();
        }

        public Rental CreateRental(int customerId, int vehicleId, DateTime startDate, DateTime endDate)
        {
            Customer customer = GetCustomerById(customerId);
            if (customer == null)
                throw new ArgumentException("Lütfen kiralama için geçerli bir müşteri seçiniz!");

            Vehicle vehicle = GetVehicleById(vehicleId);
            if (vehicle == null)
                throw new ArgumentException("Lütfen kiralama için geçerli bir araç seçiniz!");

            if (!vehicle.IsAvailable)
                throw new InvalidOperationException(string.Format("'{0}' plakalı araç şu anda KİRADA olduğu için yeniden kiralanamaz!", vehicle.PlateNumber));

            Rental rental = new Rental(_nextRentalId, customer, vehicle, startDate, endDate);
            vehicle.MarkAsRented();

            _rentals.Add(rental);
            _nextRentalId++;
            OnDataChanged();
            return rental;
        }

        public Rental ReturnVehicle(int rentalId)
        {
            Rental rental = _rentals.FirstOrDefault(r => r.Id == rentalId);
            if (rental == null)
                throw new ArgumentException("İade edilecek kiralama kaydı bulunamadı!");

            rental.CompleteReturn();
            OnDataChanged();
            return rental;
        }

        // ==================== BAŞLANGIÇ ÖRNEK VERİLERİ ====================

        private void SeedInitialData()
        {
            // Örnek Araçlar (Otomobil, SUV ve Ticari Araç — Kalıtım & Polimorfizm çeşitliliği)
            AddVehicle("Otomobil", "34 ABC 101", "Toyota", "Corolla", 2024, 1500m, 4, "Otomatik", false);
            AddVehicle("Otomobil", "06 BGY 203", "Renault", "Megane", 2023, 1350m, 4, "Otomatik", false);
            AddVehicle("SUV / Arazi", "50 KAP 050", "Peugeot", "3008", 2025, 2200m, 5, "Otomatik", true);
            AddVehicle("SUV / Arazi", "35 EGE 404", "Dacia", "Duster", 2023, 1800m, 5, "Manuel", true);
            AddVehicle("Ticari Araç", "38 KYS 777", "Ford", "Transit Custom", 2022, 2000m, 1800, "Manuel", false);
            AddVehicle("Otomobil", "07 ANT 999", "Volkswagen", "Passat", 2024, 2100m, 4, "Otomatik", false);

            // Örnek Müşteriler
            AddCustomer("Ahmet", "Yılmaz", "0532 411 22 33", "TR-341092");
            AddCustomer("Zeynep", "Kaya", "0544 822 19 05", "TR-068821");
            AddCustomer("Mehmet", "Demir", "0505 633 47 88", "TR-504412");
            AddCustomer("Elif", "Çelik", "0553 910 64 12", "TR-357734");

            // Örnek Kiralamalar (1 tanesi tamamlanmış, 2 tanesi şu anda Aktif/Kirada)
            Rental r1 = CreateRental(1, 2, DateTime.Today, DateTime.Today.AddDays(3)); // 06 BGY 203 Kirada
            Rental r2 = CreateRental(2, 3, DateTime.Today, DateTime.Today.AddDays(4)); // 50 KAP 050 Kirada
        }
    }
}
