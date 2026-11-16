<!-- Main Headline -->
<h1 align="center"> 🚘 Araç Kiralama Yönetim Sistemi — C# Windows Forms GUI </h1>
<h3 align="center"> (Vehicle Rental Management System — BGY203 / YBS223 OOP Dönem Projesi) </h3>

<div align="center">
    <img src="screenshots/00_banner.png" alt="Vehicle Rental Management System Banner" width="95%">
</div>

<br>

Bu projede; **Nesne Tabanlı Programlama (Object-Oriented Programming - OOP)** dersi kapsamında C# programlama dili ve **Windows Forms (WinForms)** grafiksel kullanıcı arayüzü kullanılarak modüler, hataya dayanıklı ve çalışır durumda bir **Araç Kiralama Yönetim Sistemi (Vehicle Rental Management System)** geliştirilmiştir.

Projenin temel odağı yalnızca ekleme, listeleme, güncelleme ve silme (*CRUD*) işlemleri değil; bu işlemlerin **Kapsülleme (Encapsulation)**, **Kalıtım (Inheritance)**, **Çok Biçimlilik (Polymorphism)** ve **Soyutlama (Abstraction)** ilkelerine birebir uygun olarak tasarlanması ve tüm kullanıcı girdilerinin çok katmanlı doğrulama (*Validation*) mekanizmasıyla korunmasıdır.

---

## 📌 Geliştirici ve Ders Bilgileri

| Bilgi | Açıklama |
| :--- | :--- |
| **Öğrenci Adı Soyadı** | **Mehmet Arda Yenener** |
| **Öğrenci Numarası** | **25905017** |
| **Bölüm** | Yazılım Geliştirme |
| **Ders Kodu ve Adı** | BGY203 / YBS223 — Nesne Tabanlı Programlama |
| **Öğretim Elemanı** | Dr. Öğr. Üyesi Tohid YOUSEFİ |
| **Repository Adı** | `25905017_MehmetArdaYenener_VehicleRentalSystem` |
| **GitHub Bağlantısı** | `https://github.com/ardayenener33-prog/25905017_MehmetArdaYenener_VehicleRentalSystem` |
| **Teslim Tarihi** | 20 / 11 / 2026 |

---

## 🛠️ Kullanılan Teknolojiler, Kütüphaneler ve C# Yapıları

* **C# & .NET Framework 4.8** (`System`, `System.Linq`, `System.Text.RegularExpressions`)
* **Windows Forms (`System.Windows.Forms` & `System.Drawing`)** — `UserControl` tabanlı modüler ekran mimarisi
* **Generic Koleksiyonlar (`System.Collections.Generic.List<T>`)** — `List<Vehicle>`, `List<Customer>`, `List<Rental>`
* **Olaylar ve Delegeler (`EventHandler`)** — `DataChanged` olayı ile modüller arası anlık senkronizasyon
* **İstisna Yönetimi (`try-catch`, `ArgumentException`, `InvalidOperationException`)** — Hatalı veya anlamsız girdilere karşı tam koruma

---

## 🏛️ OOP Mimarisi ve Sınıf Tasarımı

Projede iş mantığı (`Models/` ve `Services/`) ile arayüz kodları (`Forms/`) birbirinden tamamen ayrılmıştır:

* 🔹 **Soyutlama (Abstraction):**
  * `IRentable` *(Interface)*: Kiralanabilir tüm nesneler için `IsAvailable`, `CalculateRentalPrice(int days)`, `MarkAsRented()` ve `MarkAsReturned()` sözleşmesini tanımlar.
  * `Vehicle` *(Abstract Class)*: `IRentable` arayüzünü uygular; tüm araçlar için ortak alanları ve soyut `CalculateRentalPrice(int days)` metodunu barındırır.
* 🔹 **Kalıtım (Inheritance):**
  * `Car : Vehicle` *(Otomobil)*: Temel sınıftan kalıtım alır; kendisine özgü `DoorCount` (Kapı Sayısı) ve `TransmissionType` (Vites Tipi) özelliklerini ekler.
  * `Suv : Vehicle` *(SUV / Arazi Aracı)*: Temel sınıftan kalıtım alır; kendisine özgü `IsFourWheelDrive` (4x4 Çekiş) özelliğini ekler.
  * `CommercialVehicle : Vehicle` *(Ticari Araç)*: Temel sınıftan kalıtım alır; kendisine özgü `LoadCapacityKg` (Yük Kapasitesi) özelliğini ekler.
* 🔹 **Çok Biçimlilik (Polymorphism):**
  * `CalculateRentalPrice(int days)` metodu her alt sınıfta kendi fiyatlandırma kuralına göre `override` edilmiştir:
    * **Otomobil (`Car`):** Standart `Günlük Ücret × Gün` (7 gün ve üzeri kiralamalarda **%10 uzun dönem indirimi**).
    * **SUV (`Suv`):** 4x4 arazi araçlarında **+%10 arazi güvence payı** eklenir.
    * **Ticari Araç (`CommercialVehicle`):** Ağır yük ve ticari kasko payı olarak **+%15 ek tarife** uygulanır.
* 🔹 **Kapsülleme (Encapsulation) ve Akıllı Katalog / İsim Doğrulaması (`VehicleCatalog` & `Customer`):**
  * Sınıflardaki hiçbir alan `public` değildir (`private` tanımlanmıştır). Tüm veriler kontrollü `Property` (`get`/`set`) yapılarıyla korunur.
  * **`VehicleCatalog` Sınıfı (55 Dünya Markası & 450+ Gerçek Model):** Yurt içi ve yurt dışındaki (`Alfa Romeo`, `Aston Martin`, `Audi`, `Bentley`, `BMW`, `Bugatti`, `BYD`, `Cadillac`, `Chevrolet`, `Citroen`, `Dodge`, `Ferrari`, `Ford`, `Honda`, `Hyundai`, `Jaguar`, `Jeep`, `Kia`, `Lamborghini`, `Land Rover`, `Lexus`, `Maserati`, `Mazda`, `McLaren`, `Mercedes-Benz`, `Mini`, `Nissan`, `Opel`, `Peugeot`, `Porsche`, `Renault`, `Rolls-Royce`, `Skoda`, `Subaru`, `Tesla`, `Togg`, `Toyota`, `Volkswagen`, `Volvo` vb.) 55 resmi araç markasını ve her markaya ait gerçek modelleri tutar. Marka alanına `ci` yazıldığında otomatik olarak `Citroen` tamamlanır ve yan kutuda yalnızca gerçek `Citroen` modelleri listelenir. Rastgele veya tanımsız marka/model girişleri (`asdfg`, `qwert123` vb.) doğrudan `Property set` katmanında reddedilir.
  * **Müşteri Ad/Soyad Fonetik Doğrulaması ve Otomatik Öneri:** Müşteri Ad ve Soyad alanlarında otomatik tamamlama (`AutoComplete`) bulunur; ayrıca Türkçe ünlü/ünsüz dengesi, ardışık sessiz harf sınırı ve klavye dizilimi (`asdfg`, `qwert`, `trklm` vb.) kontrolü yapılarak rastgele isim/soyisim girişi kesin olarak engellenir.

---

## 📂 Proje Klasör ve Dosya Yapısı

```text
25905017_MehmetArdaYenener_VehicleRentalSystem/
│
├── 01_SourceCode/
│   ├── VehicleRentalSystem.sln                 # Visual Studio Solution dosyası
│   └── VehicleRentalSystem/
│       ├── VehicleRentalSystem.csproj          # C# Proje dosyası
│       ├── Program.cs                          # Uygulama ana giriş noktası
│       ├── Forms/
│       │   ├── MainForm.cs                     # Sol menülü (Sidebar) ana pencere
│       │   ├── DashboardControl.cs             # 1. Ana Sayfa (Dashboard) modülü
│       │   ├── VehicleManagementControl.cs     # 2. Araç Yönetimi modülü
│       │   ├── CustomerManagementControl.cs    # 3. Müşteri Yönetimi modülü
│       │   ├── RentalCreationControl.cs        # 4. Araç Kiralama modülü
│       │   ├── VehicleReturnControl.cs         # 5. Araç İade modülü
│       │   └── UiTheme.cs                      # Ortak görsel tema ve tablo stili
│       ├── Models/
│       │   ├── IRentable.cs                    # Kiralanabilir nesne arayüzü (Interface)
│       │   ├── VehicleCatalog.cs               # 26 resmi marka ve 200+ gerçek model katalogu
│       │   ├── Vehicle.cs                      # Soyut temel araç sınıfı (Abstract Class)
│       │   ├── Car.cs                          # Otomobil alt sınıfı (Inheritance & Override)
│       │   ├── Suv.cs                          # SUV alt sınıfı (Inheritance & Override)
│       │   ├── CommercialVehicle.cs            # Ticari Araç alt sınıfı (Inheritance & Override)
│       │   ├── Customer.cs                     # Kapsüllenmiş Müşteri sınıfı
│       │   ├── Rental.cs                       # Kiralama sözleşmesi sınıfı
│       │   └── Enums.cs                        # VehicleStatus ve RentalStatus enumları
│       └── Services/
│           └── RentalManager.cs                # List<T> koleksiyon ve iş mantığı yöneticisi
│
├── 02_Application/
│   └── Release/
│       └── VehicleRentalSystem.exe             # Doğrudan çalıştırılabilir uygulama (EXE)
│
├── 03_Report/
│   └── Proje_Raporu.pdf                        # 10 bölümlü detaylı proje raporu ve testler
│
├── 04_GitHub/
│   └── README.md                               # GitHub dokümantasyonu ve repo bilgisi
│
├── screenshots/                                # Çalışan uygulamadan alınan ekran görüntüleri
└── README.md                                   # Ana proje kılavuzu
```

---

## 🚀 Projeyi Çalıştırmak İçin Gerekli Adımlar

Uygulamayı iki farklı yöntemle hemen çalıştırabilirsiniz:

### Yöntem 1: Derlenmiş Çalıştırılabilir Dosya (`.exe`) ile Hızlı Çalıştırma
* 1️⃣ `02_Application/Release/` klasörüne gidin.
* 2️⃣ **`VehicleRentalSystem.exe`** dosyasına çift tıklayın (Windows üzerinde ek kurulum gerektirmeden doğrudan açılır).

### Yöntem 2: Visual Studio ile Kaynak Koddan Derleme ve Çalıştırma
* 1️⃣ `01_SourceCode/VehicleRentalSystem.sln` dosyasını **Visual Studio** ile açın.
* 2️⃣ Üst menüden `Build -> Build Solution` (`Ctrl + Shift + B`) seçeneğine tıklayın.
* 3️⃣ `Start` (`F5`) butonuna basarak uygulamayı başlatın.

---

<h2 align="center"> 🖥️ Uygulama Nasıl Çalışır? (Adım Adım Görsel Kılavuz) </h2>

Uygulama açıldığında sol taraftaki navigasyon menüsü üzerinden **5 temel modüle** tek tıklamayla erişilir.

---

# 1. Ana Sayfa (Dashboard) Modülü

Uygulama başladığında kullanıcıyı **Ana Sayfa (Dashboard)** karşılar:

* 1️⃣ Üst kısımdaki 6 özet kartta **Toplam Araç**, **Müsait Araç**, **Kiradaki Araç**, **Toplam Müşteri**, **Aktif Kiralama** ve **Toplam Ciro** bilgileri sabit metin olarak değil, doğrudan `List<T>` koleksiyonlarından hesaplanarak canlı gösterilir.
* 2️⃣ Sol tabloda güncel kiralama hareketleri, sağ tabloda ise hemen kiralanabilecek **Müsait Araç Filosu** listelenir.
* 3️⃣ Sağ üstteki `+ Yeni Kiralama` veya `↩ Araç İade Al` butonlarıyla ilgili ekranlara hızlı geçiş yapılabilir.

![Dashboard Ekranı](screenshots/01_dashboard.png)

---

# 2. Araç Yönetimi Modülü

Sol menüden **`2. Araç Yönetimi`** seçildiğinde filodaki araçlar üzerinde ekleme, güncelleme ve silme işlemleri yapılır:

* 1️⃣ Kullanıcı önce **Araç Kategorisini** (`Otomobil`, `SUV / Arazi` veya `Ticari Araç`) seçer; seçilen alt sınıfa göre sağ alttaki özel alan (`Kapı Sayısı & Vites Tipi`, `4x4 Çekiş` veya `Yük Kapasitesi Kg`) dinamik olarak değişir.
* 2️⃣ Plaka, Marka, Model, Üretim Yılı ve Günlük Kira Ücreti girilerek `➕ Araç Ekle` butonuna tıklanır.
* 3️⃣ Tablodan bir araca tıklandığında bilgiler forma dolar; `✏️ Güncelle` ile düzenlenir veya `🗑️ Aracı Sil` ile silinir (**Kirada olan veya geçmiş kiralama kaydı bulunan araçların silinmesi sistem tarafından engellenir!**).

![Araç Yönetimi Ekranı](screenshots/02_vehicle_management.png)

### 🛡️ Doğrulama Kalkanı 1: Mükerrer Plaka (Plaka Tekrarı) Engeli
Sistemde zaten kayıtlı olan bir plaka (Örn: `34 ABC 101`) tekrar eklenmeye çalışıldığında sistem bunu anında yakalar ve reddeder:

![Plaka Tekrarı Hatası](screenshots/03_validation_duplicate_plate.png)

### 🛡️ Doğrulama Kalkanı 2: Rastgele / Tanımsız Marka ve Model Girişi Engeli (`VehicleCatalog`)
Kullanıcı Marka kutusuna `ci` yazdığında otomatik olarak **`Citroen`** önerilir ve Model kutusunda sadece gerçek Citroen modelleri (`C3`, `C4`, `C4 X`, `C5 Aircross` vb.) açılır. Eğer kullanıcı katalogda bulunmayan rastgele bir marka (`asdfg_rastgele`), model (`qwert123`) veya negatif ücret (`-500`) yazarsa kapsülleme katmanı işlemi anında durdurur:

![Geçersiz Araç Girdisi Hatası](screenshots/04_validation_invalid_vehicle_input.png)

---

# 3. Müşteri Yönetimi Modülü

Sol menüden **`3. Müşteri Yönetimi`** seçildiğinde müşteri kayıtları yönetilir:

* 1️⃣ Müşterinin **Adı**, **Soyadı**, **Telefon Numarası** (`05XX XXX XX XX`) ve **Ehliyet Numarası** girilerek `➕ Müşteri Ekle` butonuna tıklanır.
* 2️⃣ Tablodan seçilen müşteri güncellenebilir veya silinebilir (**Üzerinde aktif kiralama bulunan müşterinin silinmesi engellenir!**).

![Müşteri Yönetimi Ekranı](screenshots/05_customer_management.png)

### 🛡️ Doğrulama Kalkanı 3: Rastgele Müşteri Adı / Soyadı (`asdfg`, `trklm`), Boş Alan ve Geçersiz Telefon Engeli
Müşteri adına veya soyadına rastgele harf dizileri (`asdfg`, `trklm`), rakam/sembol yazıldığında, zorunlu alanlar boş bırakıldığında veya geçersiz telefon numarası (`12345`) girildiğinde sistem uyarı verir ve hatalı kayda izin vermez:

![Müşteri Doğrulama Hatası](screenshots/06_validation_customer_input.png)

---

# 4. Araç Kiralama ve Polimorfik Ücret Hesaplama Modülü

Sol menüden **`4. Araç Kiralama`** seçildiğinde yeni kiralama sözleşmesi oluşturulur:

* 1️⃣ Kayıtlı müşteriler arasından müşteri seçilir.
* 2️⃣ **Müsait Araç Seçiniz** kutusunda **yalnızca durumu `Müsait` olan araçlar** listelenir (`Kirada` olan araçlar seçilemez).
* 3️⃣ Başlangıç ve bitiş tarihleri seçildiği anda sağdaki mavi bilgi kutusunda kiralama gün sayısı ve aracın alt sınıfına (`Car`, `Suv`, `CommercialVehicle`) göre **`override CalculateRentalPrice(int days)`** metoduyla hesaplanan toplam ücret canlı olarak gösterilir.
* 4️⃣ `✅ Kiralamayı Onayla ve Kaydet` butonuna basıldığında kiralama kaydı oluşturulur ve aracın durumu otomatik olarak **`Kirada`** yapılır.

![Araç Kiralama Ekranı](screenshots/07_rental_creation.png)

### 🛡️ Doğrulama Kalkanı 4: Geçersiz Tarih (Bitiş Tarihi < Başlangıç Tarihi) Engeli
Bitiş tarihi başlangıç tarihinden önce seçildiğinde hem önizleme ekranında kırmızı hata gösterilir hem de kiralama işlemi engellenir:

![Geçersiz Tarih Hatası](screenshots/08_validation_invalid_dates.png)

---

# 5. Araç İade Modülü

Sol menüden **`5. Araç İade İşlemleri`** seçildiğinde kiradaki araçların teslim alınma süreci yürütülür:

* 1️⃣ Üst tabloda yalnızca **Aktif (Kirada)** olan sözleşmeler listelenir.
* 2️⃣ Kullanıcı iade alınacak sözleşmeye tıklar ve sağ üstteki `✅ Seçili Aracı İade Al (Teslim Al)` butonuna basar.

![Araç İade Ekranı](screenshots/09_vehicle_return.png)

* 3️⃣ İade tamamlandığında sözleşme durumu **`Tamamlandı`** olarak alt tabloya aktarılır, aracın durumu yeniden **`Müsait`** yapılır ve Dashboard sayaçları otomatik güncellenir!

![Araç İade Tamamlandı Ekranı](screenshots/10_vehicle_return_completed.png)

---

<p align="center">
  <b>Kapadokya Üniversitesi • BGY203 / YBS223 Nesne Tabanlı Programlama Proje Ödevi (2026)</b><br>
  Geliştirici: <b>Mehmet Arda Yenener (25905017)</b> — Yazılım Geliştirme
</p>
